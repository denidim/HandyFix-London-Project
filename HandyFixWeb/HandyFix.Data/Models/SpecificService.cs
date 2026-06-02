namespace HandyFix.Data.Models
{
    public class SpecificService
    {
        public int Id { get; set; }
        public string Name { get; set; } // напр. "TV Mounting", "Fix Dripping Tap"
        public string Description { get; set; }
        public decimal? PricePerHour { get; set; } // по договаряне или фиксирана
        public bool IsPopular { get; set; } // Ако е true -> отива директно на началната страница!

        public int IndustryCategoryId { get; set; }
        public IndustryCategory IndustryCategory { get; set; }
    }
}