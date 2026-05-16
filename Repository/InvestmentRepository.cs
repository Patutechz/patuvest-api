using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class InvestmentRepository : IInvestmentRepository
    {
        private readonly ApplicationDBContext _context;

        public InvestmentRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<InvestmentPlan>> GetAllPlansAsync()
        {
            return await _context.InvestmentPlans
                // .Where(p => p.IsActive)
                // .OrderBy(p => p.MinimumAmount)
                .ToListAsync();
        }

        public async Task<InvestmentPlan?> GetPlanByIdAsync(int planId)
        {
            return await _context.InvestmentPlans.FindAsync(planId);
        }

        public async Task<Investment> CreateAsync(Investment investment)
        {
            await _context.Investments.AddAsync(investment);
            await _context.SaveChangesAsync();
            return investment;
        }

        public async Task<List<Investment>> GetUserInvestmentsAsync(string userId)
        {
            return await _context.Investments
                .Include(i => i.Plan)
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<Investment?> GetByIdAsync(string userId, int investmentId)
        {
            return await _context.Investments
                .Include(i => i.Plan)
                .FirstOrDefaultAsync(i => i.Id == investmentId && i.UserId == userId);
        }
    }
}