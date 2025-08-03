using BeFit.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeFit.DataAccess.Configurations
{
    public class WorkoutLogConfiguration : IEntityTypeConfiguration<WorkoutLog>
    {
        public void Configure(EntityTypeBuilder<WorkoutLog> builder)
        {

            builder.HasKey(wl => wl.Id);

            builder.Property(wl => wl.Date)
                .IsRequired();

            builder.HasOne(wl => wl.User)
                .WithMany(u => u.WorkoutLogs)
                .HasForeignKey(wl => wl.UserId);

            builder.HasOne(wl => wl.Workout)
                .WithMany()
                .HasForeignKey(wl => wl.WorkoutId);
        }
    }
}
