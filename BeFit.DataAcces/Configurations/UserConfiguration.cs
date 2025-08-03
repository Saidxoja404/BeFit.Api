using BeFit.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeFit.DataAccess.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {

            builder.HasKey(u => u.Id);

            builder.Property(u => u.UserName)
                .IsRequired(true)
                .HasMaxLength(50);

            builder.Property(u => u.Email)
                .IsRequired(true)
                .HasMaxLength(100);

            builder.Property(u => u.PasswordHash)
                .IsRequired(true);

            builder.Property(u => u.Gender)
                .HasMaxLength(20);

            builder.Property(u => u.Age);

            builder.Property(u => u.HeightCm);

            builder.Property(u => u.WeightKg);

            builder.HasMany(u => u.WorkoutLogs)
                .WithOne(w => w.User)
                .HasForeignKey(w => w.UserId);

            builder.HasMany(u => u.NutritionLogs)
                .WithOne(n => n.User)
                .HasForeignKey(n => n.UserId);
        }
    }
}
