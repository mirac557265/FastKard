using Faskart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Faskart.Configurations
{
    public class ShopConfiguration : IEntityTypeConfiguration<Shop>
    {
        public void Configure(EntityTypeBuilder<Shop> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(256);

            builder.Property(x => x.Adress).HasMaxLength(200);

            builder.HasMany(x => x.ProductShops).WithOne(x => x.Shop).HasForeignKey(x => x.ShopId);
        }
    }
}
