using api.Dtos.Investment;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/investment")]
    [ApiController]
    public class InvestmentController : ControllerBase
    {
        private readonly IInvestmentRepository _investmentRepo;
        private readonly IWalletRepository _walletRepo;
        private readonly UserManager<AppUser> _userManager;

        public InvestmentController(IInvestmentRepository investmentRepo,
            IWalletRepository walletRepo,
            UserManager<AppUser> userManager)
        {
            _investmentRepo = investmentRepo;
            _walletRepo = walletRepo;
            _userManager = userManager;
        }

        [HttpGet("plans")]
        public async Task<IActionResult> GetPlans()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var plans = await _investmentRepo.GetAllPlansAsync();
            var planDtos = plans.Select(p => p.ToInvestmentPlanDto()).ToList();

            return Ok(planDtos);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Invest([FromBody] CreateInvestRequestDto investDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var plan = await _investmentRepo.GetPlanByIdAsync(investDto.PlanId);

            if (plan == null || !plan.IsActive)
                return BadRequest(new { message = "Plan not found or inactive." });

            if (investDto.Amount < plan.MinimumAmount)
                return BadRequest(new { message = $"Minimum investment for this plan is {plan.MinimumAmount:C}." });

            if (investDto.Amount > plan.MaximumAmount)
                return BadRequest(new { message = $"Maximum investment for this plan is {plan.MaximumAmount:C}." });
            // new { message = "Plan not found or inactive." }

            var userId = User.GetUserId();
            var user = await _walletRepo.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            if (user.WalletBalance < investDto.Amount)
                return BadRequest(new { message = $"Insufficient wallet balance. Available: {user.WalletBalance:C}, Required: {investDto.Amount:C}." });

            // Debit wallet
            user.WalletBalance -= investDto.Amount;

            var investment = investDto.ToInvestmentFromCreateDto(userId, plan);
            await _investmentRepo.CreateAsync(investment);

            await _walletRepo.CreateTransactionAsync(new WalletTransaction
            {
                UserId = userId,
                Amount = investDto.Amount,
                Type = TransactionType.InvestmentDebit,
                Description = $"Investment in {plan.Name}",
                BalanceAfter = user.WalletBalance
            });

            await _walletRepo.SaveChangesAsync();

            // Attach plan for mapping
            investment.Plan = plan;

            return CreatedAtAction(nameof(GetById), new { id = investment.Id }, investment.ToInvestmentDto());
        }

        [HttpGet("my-investments")]
        [Authorize]
        public async Task<IActionResult> GetMyInvestments()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var investments = await _investmentRepo.GetUserInvestmentsAsync(userId);
            var investmentDtos = investments.Select(i => i.ToInvestmentDto()).ToList();

            return Ok(investmentDtos);
        }

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var investment = await _investmentRepo.GetByIdAsync(userId, id);

            if (investment == null)
                return NotFound(new { message = "Investment not found." });

            return Ok(investment.ToInvestmentDto());
        }
    }
}