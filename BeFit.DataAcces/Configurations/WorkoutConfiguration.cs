using BeFit.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeFit.DataAccess.Configurations
{
    public class WorkoutConfiguration : IEntityTypeConfiguration<Workout>
    {
        public void Configure(EntityTypeBuilder<Workout> builder)
        {

            builder.HasKey(w => w.Id);

            builder.Property(w => w.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(w => w.Description)
                .HasMaxLength(250);

            builder.Property(w => w.Difficulty)
                .HasMaxLength(20);

            builder.Property(w => w.DurationMinutes)
                .IsRequired();
        }
    }
}
