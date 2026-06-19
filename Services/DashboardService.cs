using FinAccountApi.Dtos;
using FinAccountApi.Models;

namespace FinAccountApi.Services;

public class DashboardService
{
    public DashboardResponseDto BuildDashboard(
        List<Account> accounts,
        List<AccountMovement> movements
    )
    {
        List<AccountMovement> deposits = movements
            .Where(movement => movement.Type.Equals("Deposit", StringComparison.OrdinalIgnoreCase))
            .ToList();

        List<AccountMovement> withdrawals = movements
            .Where(movement => movement.Type.Equals("Withdrawal", StringComparison.OrdinalIgnoreCase))
            .ToList();

        return new DashboardResponseDto
        {
            TotalAccounts = accounts.Count,
            ActiveAccounts = accounts.Count(account => account.IsActive),
            InactiveAccounts = accounts.Count(account => !account.IsActive),
            TotalBalance = accounts.Sum(account => account.Balance),
            Currency = "MXN",
            TotalMovements = movements.Count,
            TotalDeposits = deposits.Count,
            TotalWithdrawals = withdrawals.Count,
            TotalDepositedAmount = deposits.Sum(movement => movement.Amount),
            TotalWithdrawnAmount = withdrawals.Sum(movement => movement.Amount),
            GeneratedAtUtc = DateTime.UtcNow
        };
    }
}
