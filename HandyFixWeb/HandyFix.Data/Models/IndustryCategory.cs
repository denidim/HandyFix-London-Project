using System.Collections.Generic;

namespace HandyFix.Data.Models
{
    public class IndustryCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } // "Handyman" или "Plumbing"
        public string Icon { get; set; } // Емоджи или клас за иконка
        public ICollection<SpecificService> Services { get; set; } = new List<SpecificService>();
    }
}