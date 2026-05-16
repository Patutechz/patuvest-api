using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class WalletRepository : IWalletRepository
    {
        private readonly ApplicationDBContext _context;

        public WalletRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<AppUser?> GetUserWithTransactionsAsync(string userId)
        {
            return await _context.Users
                .Include(u => u.WalletTransactions.OrderByDescending(t => t.CreatedAt).Take(10))
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<AppUser?> GetUserByIdAsync(string userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<WalletTransaction> CreateTransactionAsync(WalletTransaction transaction)
        {
            await _context.WalletTransactions.AddAsync(transaction);
            return transaction;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}