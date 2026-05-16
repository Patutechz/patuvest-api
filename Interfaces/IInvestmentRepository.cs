using api.Models;

namespace api.Interfaces
{
    public interface IInvestmentRepository
    {
        Task<List<InvestmentPlan>> GetAllPlansAsync();
        Task<InvestmentPlan?> GetPlanByIdAsync(int planId);
        Task<Investment> CreateAsync(Investment investment);
        Task<List<Investment>> GetUserInvestmentsAsync(string userId);
        Task<Investment?> GetByIdAsync(string userId, int investmentId);
    }
}