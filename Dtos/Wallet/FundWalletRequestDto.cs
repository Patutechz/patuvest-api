using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Wallet
{
    public class FundWalletRequestDto
    {
        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
    }
}