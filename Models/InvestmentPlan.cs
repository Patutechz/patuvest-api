using System.ComponentModel.DataAnnotations.Schema;
namespace api.Models
{
    [Table("InvestmentPlans")]
    public class InvestmentPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal MinimumAmount { get; set; }
        public decimal MaximumAmount { get; set; }
        public decimal ReturnRate { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Investment> Investments { get; set; } = new List<Investment>();
    }
}