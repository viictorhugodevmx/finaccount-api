namespace FinAccountApi.Dtos;

public class AccountMovementResponseDto
{
    public Guid Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
