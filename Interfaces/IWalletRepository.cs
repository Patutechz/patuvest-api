using api.Models;

namespace api.Interfaces
{
    public interface IWalletRepository
    {
        Task<AppUser?> GetUserWithTransactionsAsync(string userId);
        Task<AppUser?> GetUserByIdAsync(string userId);
        Task<WalletTransaction> CreateTransactionAsync(WalletTransaction transaction);
        Task SaveChangesAsync();
    }
}