using Microsoft.EntityFrameworkCore;
using BeFit.DataAccess.Entities;

namespace BeFit.DataAccess
{
    public class MainContext : DbContext
    {
        public MainContext(DbContextOptions<MainContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<WorkoutLog> WorkoutLogs { get; set; }
        public DbSet<NutritionLog> NutritionLogs { get; set; }
        public DbSet<MotivationQuote> MotivationQuotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Hammasini avtomatik topish
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MainContext).Assembly);
        }
    }
}
