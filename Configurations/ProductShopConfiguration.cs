using Faskart.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Faskart.Configurations
{
    public class ProductShopConfiguration : IEntityTypeConfiguration<ProductShop>
    {
        public void Configure(EntityTypeBuilder<ProductShop> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Product).WithMany(x => x.ProductShops).HasForeignKey(x => x.ProductId);

            builder.HasOne(x => x.Shop).WithMany(x => x.ProductShops).HasForeignKey(x => x.ShopId);
        }
    }
}
