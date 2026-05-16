using Microsoft.AspNetCore.Identity;
namespace api.Models
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public decimal WalletBalance { get; set; } = 10;
        public string Address { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Investment> Investments { get; set; } = new List<Investment>();
        public List<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();
    }
}