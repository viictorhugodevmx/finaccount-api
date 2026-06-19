using FinAccountApi.Dtos;
using FinAccountApi.Models;

namespace FinAccountApi.Validators;

public class AccountMovementValidator
{
    public ApiResponse<AccountMovementResponseDto>? Validate(
        Account account,
        CreateAccountMovementRequestDto request
    )
    {
        if (!account.IsActive)
        {
            return ApiResponse<AccountMovementResponseDto>.Fail(
                $"Account {account.AccountNumber} is not active."
            );
        }

        if (request.Amount <= 0)
        {
            return ApiResponse<AccountMovementResponseDto>.Fail(
                "Movement amount must be greater than zero."
            );
        }

        bool isDeposit = request.Type.Equals("Deposit", StringComparison.OrdinalIgnoreCase);
        bool isWithdrawal = request.Type.Equals("Withdrawal", StringComparison.OrdinalIgnoreCase);

        if (!isDeposit && !isWithdrawal)
        {
            return ApiResponse<AccountMovementResponseDto>.Fail(
                "Movement type must be Deposit or Withdrawal."
            );
        }

        if (isWithdrawal && request.Amount > account.Balance)
        {
            return ApiResponse<AccountMovementResponseDto>.Fail(
                "Insufficient funds."
            );
        }

        return null;
    }
}
