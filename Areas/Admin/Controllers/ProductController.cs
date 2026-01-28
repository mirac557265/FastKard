using Faskart.Context;
using Faskart.Helpers;
using Faskart.Models;
using Faskart.ViewModels.ProductViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Faskart.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController(AppDbContext _context, IWebHostEnvironment _environment) : Controller
    {
      
        public IActionResult Index()
        {
            List<ProductGetVM> vms = _context.Products
                .Include(x => x.ProductShops)
                .ThenInclude(x => x.Shop)
                .Select(x => new ProductGetVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Weight = x.Weight,
                    Price = x.Price,
                    ImageUrl = x.ImageUrl,
                    Shops = x.ProductShops.Select(ps => ps.Shop.Name).ToList()
                })
                .ToList();

            return View(vms);
        }

        [HttpGet]
        public IActionResult Create()
        {
            SendShopsToViewBag();
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateProductVM vm)
        {
            if (vm.Price < 0)
                ModelState.AddModelError(nameof(vm.Price), "Price menfi ola bilmez");

            if (!ModelState.IsValid)
            {
                SendShopsToViewBag();
                return View(vm);
            }

            foreach (var shopId in vm.ShopIds)
            {
                if (!_context.Shops.Any(x => x.Id == shopId))
                {
                    SendShopsToViewBag();
                    ModelState.AddModelError("", "Seçilmiş mağaza mövcud deyil");
                    return View(vm);
                }
            }

            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", "Yalnız şəkil formatı");
                SendShopsToViewBag();
                return View(vm);
            }

            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("Image", "Max 2MB");
                SendShopsToViewBag();
                return View(vm);
            }

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images","cake","product");
            string imageName = vm.Image.SaveFile(folderPath);

            Product product = new()
            {
                Name = vm.Name,
                Description = vm.Description,
                Weight = vm.Weight,
                Price = vm.Price,
                ImageUrl = imageName,
                ProductShops = []
            };

            foreach (var shopId in vm.ShopIds)
            {
                product.ProductShops.Add(new ProductShop
                {
                    ShopId = shopId
                });
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var product = _context.Products
                .Include(x => x.ProductShops)
                .FirstOrDefault(x => x.Id == id);

            if (product == null) return NotFound();

            ProductUpdateVM vm = new()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Weight = product.Weight,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                ShopIds = product.ProductShops.Select(x => x.ShopId).ToList()
            };

            SendShopsToViewBag();
            return View(vm);
        }

        [HttpPost]
        public IActionResult Update(ProductUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                SendShopsToViewBag();
                return View(vm);
            }

            var product = _context.Products
                .Include(x => x.ProductShops)
                .FirstOrDefault(x => x.Id == vm.Id);

            if (product == null) return NotFound();

            foreach (var shopId in vm.ShopIds)
            {
                if (!_context.Shops.Any(x => x.Id == shopId))
                {
                    SendShopsToViewBag();
                    ModelState.AddModelError("", "Seçilmiş mağaza mövcud deyil");
                    return View(vm);
                }
            }

            product.Name = vm.Name;
            product.Description = vm.Description;
            product.Weight = vm.Weight;
            product.Price = vm.Price;

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images", "cake", "product");

            if (vm.Image is not null)
            {
                if (!vm.Image.CheckType("image"))
                {
                    ModelState.AddModelError("Image", "Yalnız şəkil formatı");
                    SendShopsToViewBag();
                    return View(vm);
                }

                if (!vm.Image.CheckSize(2))
                {
                    ModelState.AddModelError("Image", "Max 2MB");
                    SendShopsToViewBag();
                    return View(vm);
                }

                string oldPath = Path.Combine(folderPath, product.ImageUrl);
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);

                product.ImageUrl = vm.Image.SaveFile(folderPath);
            }

            product.ProductShops = [];
            foreach (var shopId in vm.ShopIds)
            {
                product.ProductShops.Add(new ProductShop
                {
                    ShopId = shopId,
                    ProductId = product.Id
                });
            }

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var product = _context.Products
                .Include(x => x.ProductShops)
                .FirstOrDefault(x => x.Id == id);

            if (product == null) return NotFound();

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images", "cake", "product");
            string path = Path.Combine(folderPath, product.ImageUrl);

            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Detail(int id)
        {
            var product = _context.Products
                .Include(x => x.ProductShops)
                .ThenInclude(x => x.Shop)
                .Select(x => new ProductGetVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Weight = x.Weight,
                    Price = x.Price,
                    ImageUrl = x.ImageUrl,
                    Shops = x.ProductShops.Select(ps => ps.Shop.Name).ToList()
                })
                .FirstOrDefault(x => x.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }

        private void SendShopsToViewBag()
        {
            ViewBag.Shops = _context.Shops
                   .Select(s => new SelectListItem
                   {
                       Value = s.Id.ToString(),
                       Text = s.Name
                   })
                   .ToList();
        }
    }
}
