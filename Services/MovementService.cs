using FinAccountApi.Dtos;
using FinAccountApi.Models;

namespace FinAccountApi.Services;

public class MovementService
{
    private readonly List<AccountMovement> _movements = new()
    {
        new AccountMovement
        {
            Id = Guid.NewGuid(),
            AccountNumber = "ACC-1001",
            Type = "Deposit",
            Amount = 5000.00m,
            Currency = "MXN",
            Description = "Payroll deposit",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
        },
        new AccountMovement
        {
            Id = Guid.NewGuid(),
            AccountNumber = "ACC-1001",
            Type = "Withdrawal",
            Amount = 750.25m,
            Currency = "MXN",
            Description = "ATM withdrawal",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
        },
        new AccountMovement
        {
            Id = Guid.NewGuid(),
            AccountNumber = "ACC-1002",
            Type = "Deposit",
            Amount = 2500.00m,
            Currency = "MXN",
            Description = "Transfer received",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
        }
    };

    public List<AccountMovement> GetRawMovements()
    {
        return _movements;
    }

    public List<AccountMovementResponseDto> GetMovementsByAccountNumber(string accountNumber)
    {
        return GetRawMovementsByAccountNumber(accountNumber)
            .OrderByDescending(movement => movement.CreatedAtUtc)
            .Select(MapToResponseDto)
            .ToList();
    }

    public List<AccountMovement> GetRawMovementsByAccountNumber(string accountNumber)
    {
        return _movements
            .Where(movement =>
                movement.AccountNumber.Equals(
                    accountNumber,
                    StringComparison.OrdinalIgnoreCase
                )
            )
            .ToList();
    }

    public AccountMovementResponseDto CreateMovement(
        Account account,
        CreateAccountMovementRequestDto request
    )
    {
        AccountMovement movement = new AccountMovement
        {
            Id = Guid.NewGuid(),
            AccountNumber = account.AccountNumber,
            Type = NormalizeMovementType(request.Type),
            Amount = request.Amount,
            Currency = account.Currency,
            Description = request.Description.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _movements.Add(movement);

        return MapToResponseDto(movement);
    }

    private static string NormalizeMovementType(string type)
    {
        if (type.Equals("Deposit", StringComparison.OrdinalIgnoreCase))
        {
            return "Deposit";
        }

        return "Withdrawal";
    }

    private static AccountMovementResponseDto MapToResponseDto(AccountMovement movement)
    {
        return new AccountMovementResponseDto
        {
            Id = movement.Id,
            AccountNumber = movement.AccountNumber,
            Type = movement.Type,
            Amount = movement.Amount,
            Currency = movement.Currency,
            Description = movement.Description,
            CreatedAtUtc = movement.CreatedAtUtc
        };
    }
}
