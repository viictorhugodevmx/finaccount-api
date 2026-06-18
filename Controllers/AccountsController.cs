using FinAccountApi.Dtos;
using FinAccountApi.Models;
using FinAccountApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinAccountApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly AccountService _accountService;
    private readonly MovementService _movementService;

    public AccountsController(
        AccountService accountService,
        MovementService movementService
    )
    {
        _accountService = accountService;
        _movementService = movementService;
    }

    [HttpGet]
    public ActionResult<List<AccountResponseDto>> GetAccounts()
    {
        return Ok(_accountService.GetAccounts());
    }

    [HttpGet("{accountNumber}")]
    public ActionResult<AccountResponseDto> GetAccountByNumber(string accountNumber)
    {
        AccountResponseDto? account = _accountService.GetAccountByNumber(accountNumber);

        if (account is null)
        {
            return NotFound(new { message = $"Account {accountNumber} was not found." });
        }

        return Ok(account);
    }

    [HttpPost]
    public ActionResult<AccountResponseDto> CreateAccount(
        [FromBody] CreateAccountRequestDto request
    )
    {
        if (string.IsNullOrWhiteSpace(request.AccountNumber))
            return BadRequest(new { message = "Account number is required." });

        if (string.IsNullOrWhiteSpace(request.CustomerName))
            return BadRequest(new { message = "Customer name is required." });

        if (request.InitialBalance < 0)
            return BadRequest(new { message = "Initial balance cannot be negative." });

        if (string.IsNullOrWhiteSpace(request.Currency))
            return BadRequest(new { message = "Currency is required." });

        AccountResponseDto? createdAccount = _accountService.CreateAccount(request);

        if (createdAccount is null)
        {
            return Conflict(new { message = $"Account {request.AccountNumber} already exists." });
        }

        return CreatedAtAction(
            nameof(GetAccountByNumber),
            new { accountNumber = createdAccount.AccountNumber },
            createdAccount
        );
    }

    [HttpPatch("{accountNumber}/status")]
    public ActionResult<AccountResponseDto> UpdateAccountStatus(
        string accountNumber,
        [FromBody] UpdateAccountStatusRequestDto request
    )
    {
        AccountResponseDto? updatedAccount =
            _accountService.UpdateAccountStatus(accountNumber, request);

        if (updatedAccount is null)
        {
            return NotFound(new { message = $"Account {accountNumber} was not found." });
        }

        return Ok(updatedAccount);
    }

    [HttpGet("{accountNumber}/movements")]
    public ActionResult<List<AccountMovementResponseDto>> GetAccountMovements(
        string accountNumber
    )
    {
        AccountResponseDto? account = _accountService.GetAccountByNumber(accountNumber);

        if (account is null)
        {
            return NotFound(new { message = $"Account {accountNumber} was not found." });
        }

        return Ok(_movementService.GetMovementsByAccountNumber(accountNumber));
    }

    [HttpPost("{accountNumber}/movements")]
    public ActionResult<AccountMovementResponseDto> CreateAccountMovement(
        string accountNumber,
        [FromBody] CreateAccountMovementRequestDto request
    )
    {
        Account? account = _accountService.GetRawAccountByNumber(accountNumber);

        if (account is null)
        {
            return NotFound(new { message = $"Account {accountNumber} was not found." });
        }

        if (!account.IsActive)
        {
            return BadRequest(new { message = $"Account {accountNumber} is not active." });
        }

        if (request.Amount <= 0)
        {
            return BadRequest(new { message = "Movement amount must be greater than zero." });
        }

        bool isDeposit = request.Type.Equals("Deposit", StringComparison.OrdinalIgnoreCase);
        bool isWithdrawal = request.Type.Equals("Withdrawal", StringComparison.OrdinalIgnoreCase);

        if (!isDeposit && !isWithdrawal)
        {
            return BadRequest(new { message = "Movement type must be Deposit or Withdrawal." });
        }

        if (isWithdrawal && request.Amount > account.Balance)
        {
            return BadRequest(new { message = "Insufficient funds." });
        }

        AccountMovementResponseDto movement =
            _movementService.CreateMovement(account, request);

        _accountService.ApplyMovementToBalance(
            account,
            movement.Type,
            movement.Amount
        );

        return Created(
            $"/api/accounts/{accountNumber}/movements/{movement.Id}",
            movement
        );
    }
}
