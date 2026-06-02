using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HandyFix.Data.Models;

namespace HandyFix.Data.Data
{
    // Наследяваме IdentityDbContext, за да ни даде автоматично таблиците за User-и и Роли
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<IndustryCategory> IndustryCategories { get; set; }
        public DbSet<SpecificService> SpecificServices { get; set; }
        public DbSet<Enquiry> Enquiries { get; set; }
        public DbSet<EnquiryPhoto> EnquiryPhotos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Конфигурираме прецизността на цената, за да няма заобляне в базата при британските лири (£)
            builder.Entity<SpecificService>()
                .Property(s => s.PricePerHour)
                .HasPrecision(18, 2);
        }
    }
}