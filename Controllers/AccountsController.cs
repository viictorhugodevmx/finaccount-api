using FinAccountApi.Dtos;
using FinAccountApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinAccountApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly AccountService _accountService;

    public AccountsController(AccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet]
    public ActionResult<List<AccountResponseDto>> GetAccounts()
    {
        List<AccountResponseDto> accounts = _accountService.GetAccounts();

        return Ok(accounts);
    }

    [HttpGet("{accountNumber}")]
    public ActionResult<AccountResponseDto> GetAccountByNumber(string accountNumber)
    {
        AccountResponseDto? account = _accountService.GetAccountByNumber(accountNumber);

        if (account is null)
        {
            return NotFound(new
            {
                message = $"Account {accountNumber} was not found."
            });
        }

        return Ok(account);
    }

    [HttpPost]
    public ActionResult<AccountResponseDto> CreateAccount(
        [FromBody] CreateAccountRequestDto request
    )
    {
        if (string.IsNullOrWhiteSpace(request.AccountNumber))
        {
            return BadRequest(new
            {
                message = "Account number is required."
            });
        }

        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            return BadRequest(new
            {
                message = "Customer name is required."
            });
        }

        if (request.InitialBalance < 0)
        {
            return BadRequest(new
            {
                message = "Initial balance cannot be negative."
            });
        }

        if (string.IsNullOrWhiteSpace(request.Currency))
        {
            return BadRequest(new
            {
                message = "Currency is required."
            });
        }

        AccountResponseDto? createdAccount = _accountService.CreateAccount(request);

        if (createdAccount is null)
        {
            return Conflict(new
            {
                message = $"Account {request.AccountNumber} already exists."
            });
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
            return NotFound(new
            {
                message = $"Account {accountNumber} was not found."
            });
        }

        return Ok(updatedAccount);
    }
}
