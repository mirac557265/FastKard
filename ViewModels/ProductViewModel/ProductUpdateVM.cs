namespace Faskart.ViewModels.ProductViewModel
{
    public class ProductUpdateVM
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public string Weight { get; set; }
        public decimal Price { get; set; }

        public string ImageUrl { get; set; }

        public IFormFile? Image { get; set; }

        public List<int> ShopIds { get; set; } = new();
    }
}
