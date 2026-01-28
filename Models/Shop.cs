namespace Faskart.Models
{
    public class Shop
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Adress { get; set; }

        public ICollection<ProductShop> ProductShops { get; set; }
    }
}
