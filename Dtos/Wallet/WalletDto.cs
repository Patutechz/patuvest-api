namespace api.Dtos.Wallet
{
    public class WalletDto
    {
        public string UserId { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public List<WalletTransactionDto> RecentTransactions { get; set; } = new List<WalletTransactionDto>();
    }

    public class WalletTransactionDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal BalanceAfter { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}