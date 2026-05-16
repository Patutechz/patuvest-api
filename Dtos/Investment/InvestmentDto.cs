namespace api.Dtos.Investment
{
    public class InvestmentDto
    {
        public int Id { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string PlanDescription { get; set; } = string.Empty;
        public decimal AmountInvested { get; set; }
        public decimal ExpectedReturn { get; set; }
        public decimal ReturnRate { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime MaturityDate { get; set; }
        public int DaysRemaining { get; set; }
    }
}