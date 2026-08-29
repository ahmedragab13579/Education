using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(c => c.InstructorName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Category)
                .HasMaxLength(200);

            builder.Property(c => c.Link)
                .HasMaxLength(1000);

            builder.Property(c => c.Price)
                .HasColumnType("decimal(18,2)");

            builder.Property(c => c.ImageUrl)
                .HasMaxLength(500);

            builder.Property(c => c.ImagePublicId)
                .HasMaxLength(200);

            builder.HasIndex(c => c.Category);
            builder.HasIndex(c => c.IsActive);
            builder.HasIndex(c => c.Rating);

            builder.HasMany(c => c.Lessons)
                .WithOne(l => l.Course)
                .HasForeignKey(l => l.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure backing field for encapsulation
            builder.Navigation(c => c.Lessons)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
