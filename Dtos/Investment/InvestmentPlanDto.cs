namespace api.Dtos.Investment
{
    public class InvestmentPlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal MinimumAmount { get; set; }
        public decimal MaximumAmount { get; set; }
        public decimal ReturnRate { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
    }
}