namespace api.Dtos.Account
{
    public class NewUserDto
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public decimal WalletBalance { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}