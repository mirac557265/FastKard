using Faskart.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Faskart.Configurations
{
    public class ProductConfiguration: IEntityTypeConfiguration<Product>
    {

        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(128);

            builder.Property(x => x.Description).HasMaxLength(1024);

            builder.Property(x => x.Weight).HasMaxLength(64);

            builder.Property(x => x.Price).HasPrecision(18,2);

            builder.Property(x => x.ImageUrl).HasMaxLength(256);

            builder.HasMany(x => x.ProductShops).WithOne(x => x.Product).HasForeignKey(x => x.ProductId);
        }
    }
}
