using System;

namespace BeFit.DataAccess.Entities
{
    public class NutritionLog
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }

        public string FoodName { get; set; } = null!;
        public int Calories { get; set; }
        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
    }
}
