using FinAccountApi.Dtos;
using FinAccountApi.Models;

namespace FinAccountApi.Services;

public class AccountService
{
    private readonly List<Account> _accounts = new()
    {
        new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = "ACC-1001",
            CustomerName = "Víctor Hugo Segundo Aguilar",
            Balance = 15000.75m,
            Currency = "MXN",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        },
        new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = "ACC-1002",
            CustomerName = "Cliente Demo Bankaool",
            Balance = 8250.50m,
            Currency = "MXN",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        },
        new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = "ACC-1003",
            CustomerName = "Cliente Riesgo Demo",
            Balance = 0.00m,
            Currency = "MXN",
            IsActive = false,
            CreatedAtUtc = DateTime.UtcNow
        }
    };

    public List<Account> GetRawAccounts()
    {
        return _accounts;
    }

    public List<AccountResponseDto> GetAccounts()
    {
        return _accounts.Select(MapToResponseDto).ToList();
    }

    public AccountResponseDto? GetAccountByNumber(string accountNumber)
    {
        Account? account = FindAccountByNumber(accountNumber);

        return account is null ? null : MapToResponseDto(account);
    }

    public Account? GetRawAccountByNumber(string accountNumber)
    {
        return FindAccountByNumber(accountNumber);
    }

    public AccountResponseDto? CreateAccount(CreateAccountRequestDto request)
    {
        bool accountAlreadyExists = _accounts.Any(account =>
            account.AccountNumber.Equals(
                request.AccountNumber,
                StringComparison.OrdinalIgnoreCase
            )
        );

        if (accountAlreadyExists)
        {
            return null;
        }

        Account account = new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = request.AccountNumber.Trim().ToUpperInvariant(),
            CustomerName = request.CustomerName.Trim(),
            Balance = request.InitialBalance,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _accounts.Add(account);

        return MapToResponseDto(account);
    }

    public AccountResponseDto? UpdateAccountStatus(
        string accountNumber,
        UpdateAccountStatusRequestDto request
    )
    {
        Account? account = FindAccountByNumber(accountNumber);

        if (account is null)
        {
            return null;
        }

        account.IsActive = request.IsActive;

        return MapToResponseDto(account);
    }

    public AccountResponseDto ApplyMovementToBalance(
        Account account,
        string movementType,
        decimal amount
    )
    {
        if (movementType.Equals("Deposit", StringComparison.OrdinalIgnoreCase))
        {
            account.Balance += amount;
        }

        if (movementType.Equals("Withdrawal", StringComparison.OrdinalIgnoreCase))
        {
            account.Balance -= amount;
        }

        return MapToResponseDto(account);
    }

    private Account? FindAccountByNumber(string accountNumber)
    {
        return _accounts.FirstOrDefault(account =>
            account.AccountNumber.Equals(
                accountNumber,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }

    private static AccountResponseDto MapToResponseDto(Account account)
    {
        return new AccountResponseDto
        {
            Id = account.Id,
            AccountNumber = account.AccountNumber,
            CustomerName = account.CustomerName,
            Balance = account.Balance,
            Currency = account.Currency,
            IsActive = account.IsActive,
            CreatedAtUtc = account.CreatedAtUtc
        };
    }
}
