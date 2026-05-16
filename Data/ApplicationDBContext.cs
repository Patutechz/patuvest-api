using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace api.Data
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationDBContext(DbContextOptions dbContextOptions)
        : base(dbContextOptions)
        {

        }

        public DbSet<InvestmentPlan> InvestmentPlans { get; set; }
        public DbSet<Investment> Investments { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Name = "User",
                    NormalizedName = "USER"
                },
            };
            builder.Entity<IdentityRole>().HasData(roles);



            // Seed investment plans
            builder.Entity<InvestmentPlan>().HasData(
                new InvestmentPlan { Id = 1, Name = "Starter Plan", Description = "Low risk entry-level plan", MinimumAmount = 100, MaximumAmount = 5000, ReturnRate = 0.08m, DurationDays = 30 },
                new InvestmentPlan { Id = 2, Name = "Growth Plan", Description = "Balanced growth over 60 days", MinimumAmount = 1000, MaximumAmount = 50000, ReturnRate = 0.15m, DurationDays = 60 },
                new InvestmentPlan { Id = 3, Name = "Premium Plan", Description = "High yield long-term investment", MinimumAmount = 5000, MaximumAmount = 500000, ReturnRate = 0.25m, DurationDays = 90 }
            );
        }
    }
}
