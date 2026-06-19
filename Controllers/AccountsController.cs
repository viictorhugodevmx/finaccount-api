using FinAccountApi.Dtos;
using FinAccountApi.Helpers;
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
    private readonly AccountSummaryService _accountSummaryService;
    private readonly AccountMovementApplicationService _accountMovementApplicationService;

    public AccountsController(
        AccountService accountService,
        MovementService movementService,
        AccountSummaryService accountSummaryService,
        AccountMovementApplicationService accountMovementApplicationService
    )
    {
        _accountService = accountService;
        _movementService = movementService;
        _accountSummaryService = accountSummaryService;
        _accountMovementApplicationService = accountMovementApplicationService;
    }

    [HttpGet]
    public ActionResult<ApiResponse<List<AccountResponseDto>>> GetAccounts()
    {
        List<AccountResponseDto> accounts = _accountService.GetAccounts();

        return Ok(ApiResponse<List<AccountResponseDto>>.Ok(
            accounts,
            "Accounts retrieved successfully."
        ));
    }

    [HttpGet("{accountNumber}")]
    public ActionResult<ApiResponse<AccountResponseDto>> GetAccountByNumber(string accountNumber)
    {
        AccountResponseDto? account = _accountService.GetAccountByNumber(accountNumber);

        if (account is null)
        {
            return NotFound(ApiResponse<AccountResponseDto>.Fail(
                $"Account {accountNumber} was not found."
            ));
        }

        return Ok(ApiResponse<AccountResponseDto>.Ok(
            account,
            "Account retrieved successfully."
        ));
    }

    [HttpPost]
    public ActionResult<ApiResponse<AccountResponseDto>> CreateAccount(
        [FromBody] CreateAccountRequestDto request
    )
    {
        if (string.IsNullOrWhiteSpace(request.AccountNumber))
            return BadRequest(ApiResponse<AccountResponseDto>.Fail("Account number is required."));

        if (string.IsNullOrWhiteSpace(request.CustomerName))
            return BadRequest(ApiResponse<AccountResponseDto>.Fail("Customer name is required."));

        if (request.InitialBalance < 0)
            return BadRequest(ApiResponse<AccountResponseDto>.Fail("Initial balance cannot be negative."));

        if (string.IsNullOrWhiteSpace(request.Currency))
            return BadRequest(ApiResponse<AccountResponseDto>.Fail("Currency is required."));

        AccountResponseDto? createdAccount = _accountService.CreateAccount(request);

        if (createdAccount is null)
        {
            return Conflict(ApiResponse<AccountResponseDto>.Fail(
                $"Account {request.AccountNumber} already exists."
            ));
        }

        return CreatedAtAction(
            nameof(GetAccountByNumber),
            new { accountNumber = createdAccount.AccountNumber },
            ApiResponse<AccountResponseDto>.Ok(
                createdAccount,
                "Account created successfully."
            )
        );
    }

    [HttpPatch("{accountNumber}/status")]
    public ActionResult<ApiResponse<AccountResponseDto>> UpdateAccountStatus(
        string accountNumber,
        [FromBody] UpdateAccountStatusRequestDto request
    )
    {
        AccountResponseDto? updatedAccount =
            _accountService.UpdateAccountStatus(accountNumber, request);

        if (updatedAccount is null)
        {
            return NotFound(ApiResponse<AccountResponseDto>.Fail(
                $"Account {accountNumber} was not found."
            ));
        }

        return Ok(ApiResponse<AccountResponseDto>.Ok(
            updatedAccount,
            "Account status updated successfully."
        ));
    }

    [HttpGet("{accountNumber}/movements")]
    public ActionResult<ApiResponse<List<AccountMovementResponseDto>>> GetAccountMovements(
        string accountNumber
    )
    {
        AccountResponseDto? account = _accountService.GetAccountByNumber(accountNumber);

        if (account is null)
        {
            return NotFound(ApiResponse<List<AccountMovementResponseDto>>.Fail(
                $"Account {accountNumber} was not found."
            ));
        }

        List<AccountMovementResponseDto> movements =
            _movementService.GetMovementsByAccountNumber(accountNumber);

        return Ok(ApiResponse<List<AccountMovementResponseDto>>.Ok(
            movements,
            "Account movements retrieved successfully."
        ));
    }

    [HttpPost("{accountNumber}/movements")]
    public ActionResult<ApiResponse<AccountMovementResponseDto>> CreateAccountMovement(
        string accountNumber,
        [FromBody] CreateAccountMovementRequestDto request
    )
    {
        OperationResult<AccountMovementResponseDto> result =
            _accountMovementApplicationService.CreateMovement(accountNumber, request);

        if (!result.Success)
        {
            return ApiResponseHelper.FromFailedOperation(this, result);
        }

        return Created(
            $"/api/accounts/{accountNumber}/movements/{result.Data!.Id}",
            ApiResponse<AccountMovementResponseDto>.Ok(
                result.Data,
                result.Message
            )
        );
    }

    [HttpGet("{accountNumber}/summary")]
    public ActionResult<ApiResponse<AccountSummaryResponseDto>> GetAccountSummary(
        string accountNumber
    )
    {
        Account? account = _accountService.GetRawAccountByNumber(accountNumber);

        if (account is null)
        {
            return NotFound(ApiResponse<AccountSummaryResponseDto>.Fail(
                $"Account {accountNumber} was not found."
            ));
        }

        List<AccountMovement> movements =
            _movementService.GetRawMovementsByAccountNumber(accountNumber);

        AccountSummaryResponseDto summary =
            _accountSummaryService.BuildSummary(account, movements);

        return Ok(ApiResponse<AccountSummaryResponseDto>.Ok(
            summary,
            "Account summary retrieved successfully."
        ));
    }
}
