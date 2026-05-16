using api.Dtos.Wallet;
using api.Models;

namespace api.Mappers
{
    public static class WalletMappers
    {
        public static WalletDto ToWalletDto(this AppUser user)
        {
            return new WalletDto
            {
                UserId = user.Id,
                Balance = user.WalletBalance,
                RecentTransactions = user.WalletTransactions
                    .Select(t => t.ToWalletTransactionDto())
                    .ToList()
            };
        }

        public static WalletTransactionDto ToWalletTransactionDto(this WalletTransaction transaction)
        {
            return new WalletTransactionDto
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Type = transaction.Type.ToString(),
                Description = transaction.Description,
                BalanceAfter = transaction.BalanceAfter,
                CreatedAt = transaction.CreatedAt
            };
        }
    }
}