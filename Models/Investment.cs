using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    public enum InvestmentStatus { Active, Matured, Cancelled }

    [Table("Investments")]
    public class Investment
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int PlanId { get; set; }
        public decimal AmountInvested { get; set; }
        public decimal ExpectedReturn { get; set; }
        public InvestmentStatus Status { get; set; } = InvestmentStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime MaturityDate { get; set; }

        public AppUser User { get; set; } = null!;
        public InvestmentPlan Plan { get; set; } = null!;
    }
}