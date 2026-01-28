using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Faskart.ViewModels.ProductViewModel
{
    public class CreateProductVM
    {
        [Required]
        [MaxLength(128)]
        public string Name { get; set; }

        [MaxLength(1024)]
        public string Description { get; set; }

        [MaxLength(64)]
        public string Weight { get; set; }

        [Precision(18,2)]
        public decimal Price { get; set; }

        
        public IFormFile Image { get; set; }

    
        public List<int> ShopIds { get; set; } = new();
    }
}
