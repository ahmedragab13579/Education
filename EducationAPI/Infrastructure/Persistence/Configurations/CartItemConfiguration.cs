using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.ToTable("CartItems");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(i => i.CourseId)
                .IsRequired();

            // Fast lookup for duplicate-check and cart aggregation
            builder.HasIndex(i => new { i.CartId, i.CourseId });

            // No EF navigation to Course — aggregates kept isolated per DDD
        }
    }
}
