namespace BeFit.DataAccess.Entities
{
    public class MotivationQuote
    {
        public int Id { get; set; }
        public string Text { get; set; } = null!;
        public string Author { get; set; } = "Unknown";
    }
}
