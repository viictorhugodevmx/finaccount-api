using FinAccountApi.Dtos;
using FinAccountApi.Models;

namespace FinAccountApi.Services;

public class AccountSummaryService
{
    public AccountSummaryResponseDto BuildSummary(
        Account account,
        List<AccountMovement> movements
    )
    {
        List<AccountMovement> deposits = movements
            .Where(movement => movement.Type.Equals("Deposit", StringComparison.OrdinalIgnoreCase))
            .ToList();

        List<AccountMovement> withdrawals = movements
            .Where(movement => movement.Type.Equals("Withdrawal", StringComparison.OrdinalIgnoreCase))
            .ToList();

        return new AccountSummaryResponseDto
        {
            AccountNumber = account.AccountNumber,
            CustomerName = account.CustomerName,
            CurrentBalance = account.Balance,
            Currency = account.Currency,
            IsActive = account.IsActive,
            TotalMovements = movements.Count,
            TotalDeposits = deposits.Count,
            TotalWithdrawals = withdrawals.Count,
            TotalDepositedAmount = deposits.Sum(movement => movement.Amount),
            TotalWithdrawnAmount = withdrawals.Sum(movement => movement.Amount)
        };
    }
}
