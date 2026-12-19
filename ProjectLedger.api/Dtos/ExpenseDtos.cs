namespace ProjectLedger.api.Dtos;

//Client sends into server
public class CreateExpenseRequest
{
    public required string Title { get; set; }
    public decimal Amount { get; set; }
}
//Server sends to client
public class ExpenseResponse
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}