using BeFit.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeFit.DataAccess.Configurations
{
    public class NutritionLogConfiguration : IEntityTypeConfiguration<NutritionLog>
    {
        public void Configure(EntityTypeBuilder<NutritionLog> builder)
        {

            builder.HasKey(n => n.Id);

            builder.Property(n => n.FoodName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(n => n.Calories)
                .IsRequired();

            builder.Property(n => n.LoggedAt)
                .IsRequired();

            builder.HasOne(n => n.User)
                .WithMany(u => u.NutritionLogs)
                .HasForeignKey(n => n.UserId);
        }
    }
}
