namespace Faskart.Models
{
    public class ProductShop
    {
        public int Id { get; set; }
        public Shop Shop { get; set; }
        public int ShopId { get; set; }

        public int ProductId { get; set; }

        public Product Product { get; set; }


    }
}
