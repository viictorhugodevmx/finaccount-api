namespace FinAccountApi.Models;

public class Account
{
    public Guid Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string Currency { get; set; } = "MXN";
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
