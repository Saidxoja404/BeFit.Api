using System;

namespace BeFit.DataAccess.Entities
{
    public class WorkoutLog
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public int WorkoutId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
        public Workout Workout { get; set; } = null!;
    }
}
