using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Investment
{
    public class CreateInvestRequestDto
    {
        [Required]
        public int PlanId { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
    }
}