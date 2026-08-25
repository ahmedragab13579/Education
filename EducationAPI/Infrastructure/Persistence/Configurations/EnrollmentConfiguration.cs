using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.ToTable("Enrollments");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.UserId)
                .IsRequired();

            builder.Property(e => e.CourseId)
                .IsRequired();

            builder.Property(e => e.EnrollmentDate)
                .IsRequired();

            builder.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .IsRequired();

            // Fast lookup for user's course list
            builder.HasIndex(e => e.UserId);

            // Composite unique index to enforce single active enrollment per course per user
            builder.HasIndex(e => new { e.UserId, e.CourseId })
                .IsUnique();
        }
    }
}
