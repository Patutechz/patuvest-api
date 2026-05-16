

using api.Dtos.Wallet;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/wallet")]
    [ApiController]
    [Authorize]
    public class WalletController : ControllerBase
    {
        private readonly IWalletRepository _walletRepo;

        public WalletController(IWalletRepository walletRepo)
        {
            _walletRepo = walletRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetWallet()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _walletRepo.GetUserWithTransactionsAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });
                // new { message = "Invalid email" }

            return Ok(user.ToWalletDto());
        }

        [HttpPost("fund")]
        public async Task<IActionResult> Fund([FromBody] FundWalletRequestDto fundDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _walletRepo.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            user.WalletBalance += fundDto.Amount;

            await _walletRepo.CreateTransactionAsync(new WalletTransaction
            {
                UserId = userId,
                Amount = fundDto.Amount,
                Type = TransactionType.Deposit,
                Description = $"Wallet funded with {fundDto.Amount:C}",
                BalanceAfter = user.WalletBalance
            });

            await _walletRepo.SaveChangesAsync();

            var updatedUser = await _walletRepo.GetUserWithTransactionsAsync(userId);
            return Ok(updatedUser!.ToWalletDto());
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] WithdrawWalletRequestDto withdrawDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _walletRepo.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            if (user.WalletBalance < withdrawDto.Amount)
                return BadRequest( new { message = $"Insufficient wallet balance. Available: {user.WalletBalance:C}." });

            user.WalletBalance -= withdrawDto.Amount;

            await _walletRepo.CreateTransactionAsync(new WalletTransaction
            {
                UserId = userId,
                Amount = withdrawDto.Amount,
                Type = TransactionType.Withdrawal,
                Description = $"Withdrawal of {withdrawDto.Amount:C}",
                BalanceAfter = user.WalletBalance
            });

            await _walletRepo.SaveChangesAsync();

            var updatedUser = await _walletRepo.GetUserWithTransactionsAsync(userId);
            return Ok(updatedUser!.ToWalletDto());
        }
    }
}