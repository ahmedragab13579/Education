using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.OrderId)
                .IsRequired();

            builder.Property(i => i.CourseId)
                .IsRequired();

            builder.Property(i => i.CourseTitle)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(i => i.PurchasePrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasIndex(i => i.OrderId);
            builder.HasIndex(i => i.CourseId);
        }
    }
}
