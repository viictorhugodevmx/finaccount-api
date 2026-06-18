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
}
