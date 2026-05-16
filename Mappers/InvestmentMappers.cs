using api.Dtos.Investment;
using api.Models;

namespace api.Mappers
{
    public static class InvestmentMappers
    {
        public static InvestmentPlanDto ToInvestmentPlanDto(this InvestmentPlan plan)
        {
            return new InvestmentPlanDto
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                MinimumAmount = plan.MinimumAmount,
                MaximumAmount = plan.MaximumAmount,
                ReturnRate = plan.ReturnRate,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive
            };
        }

        public static InvestmentDto ToInvestmentDto(this Investment investment)
        {
            return new InvestmentDto
            {
                Id = investment.Id,
                PlanName = investment.Plan.Name,
                PlanDescription = investment.Plan.Description,
                AmountInvested = investment.AmountInvested,
                ExpectedReturn = investment.ExpectedReturn,
                ReturnRate = investment.Plan.ReturnRate,
                Status = investment.Status.ToString(),
                CreatedAt = investment.CreatedAt,
                MaturityDate = investment.MaturityDate,
                DaysRemaining = Math.Max(0, (investment.MaturityDate - DateTime.UtcNow).Days)
            };
        }

        public static Investment ToInvestmentFromCreateDto(this CreateInvestRequestDto dto, string userId, InvestmentPlan plan)
        {
            return new Investment
            {
                UserId = userId,
                PlanId = plan.Id,
                AmountInvested = dto.Amount,
                // ExpectedReturn = dto.Amount + (dto.Amount * plan.ReturnRate),
                ExpectedReturn = plan.DurationDays * (dto.Amount * plan.ReturnRate),
                MaturityDate = DateTime.UtcNow.AddDays(plan.DurationDays),
                Status = InvestmentStatus.Active
            };
        }
    }
}