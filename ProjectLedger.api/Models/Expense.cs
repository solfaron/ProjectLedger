namespace ProjectLedger.api.Models;

public class Expense
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public decimal Amount { get; set; } 
    public DateTime CreatedAtUtc { get; set; }
    public string InternalNote { get; set; } = string.Empty; 
}
