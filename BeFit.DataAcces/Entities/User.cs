using System;
using System.Collections.Generic;

namespace BeFit.DataAccess.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        public int Age { get; set; }
        public double HeightCm { get; set; }
        public double WeightKg { get; set; } 
        public string Gender { get; set; } = "Unknown";

        public ICollection<WorkoutLog> WorkoutLogs { get; set; } = new List<WorkoutLog>();
        public ICollection<NutritionLog> NutritionLogs { get; set; } = new List<NutritionLog>();
    }
}
