using System;

namespace BeFit.DataAccess.Entities
{
    public class Workout
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = "";
        public string Difficulty { get; set; } = "Easy"; 
        public long DurationMinutes { get; set; }
    }
}
