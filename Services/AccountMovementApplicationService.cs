using FinAccountApi.Dtos;
using FinAccountApi.Models;
using FinAccountApi.Validators;

namespace FinAccountApi.Services;

public class AccountMovementApplicationService
{
    private readonly AccountService _accountService;
    private readonly MovementService _movementService;
    private readonly AccountMovementValidator _accountMovementValidator;

    public AccountMovementApplicationService(
        AccountService accountService,
        MovementService movementService,
        AccountMovementValidator accountMovementValidator
    )
    {
        _accountService = accountService;
        _movementService = movementService;
        _accountMovementValidator = accountMovementValidator;
    }

    public OperationResult<AccountMovementResponseDto> CreateMovement(
        string accountNumber,
        CreateAccountMovementRequestDto request
    )
    {
        Account? account = _accountService.GetRawAccountByNumber(accountNumber);

        if (account is null)
        {
            return OperationResult<AccountMovementResponseDto>.Fail(
                $"Account {accountNumber} was not found."
            );
        }

        OperationResult<bool> validationResult =
            _accountMovementValidator.Validate(account, request);

        if (!validationResult.Success)
        {
            return OperationResult<AccountMovementResponseDto>.Fail(
                validationResult.Message
            );
        }

        AccountMovementResponseDto movement =
            _movementService.CreateMovement(account, request);

        _accountService.ApplyMovementToBalance(
            account,
            movement.Type,
            movement.Amount
        );

        return OperationResult<AccountMovementResponseDto>.Ok(
            movement,
            "Account movement created successfully."
        );
    }
}
