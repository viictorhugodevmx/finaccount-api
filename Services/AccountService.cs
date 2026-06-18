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

    public List<AccountResponseDto> GetAccounts()
    {
        return _accounts
            .Select(account => new AccountResponseDto
            {
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                CustomerName = account.CustomerName,
                Balance = account.Balance,
                Currency = account.Currency,
                IsActive = account.IsActive,
                CreatedAtUtc = account.CreatedAtUtc
            })
            .ToList();
    }
}
