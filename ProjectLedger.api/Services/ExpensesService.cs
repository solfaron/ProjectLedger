using ProjectLedger.api.Dtos;
using ProjectLedger.api.Interfaces;
using ProjectLedger.api.Models;

namespace ProjectLedger.api.Services;

public class ExpensesService : IExpensesService
{
    private readonly IExpensesRepo _expenseses;

    public ExpensesService(IExpensesRepo expensesesRepo)
    {
        _expenseses =  expensesesRepo;
    }

    public List<ExpenseResponse> GetAll()
    {
        var result = _expenseses.GetAll();
        return result.Select(e => ToResponse(e)).ToList();
    }

    public ExpenseResponse? GetById(int id)
    {
        var result = _expenseses.GetById(id);
        return result != null ? ToResponse(result) : null;
    }

    public (ExpenseResponse? response, string? error) Create(CreateExpenseRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return (null, "Title is required");
        }
        if (request.Amount <= 0)
        {
            return (null, "Amount cannot be negative");
        }

        Expense expense = new Expense
        {
            Title = request.Title.Trim(),
            Amount = request.Amount,
            CreatedAtUtc = DateTime.UtcNow,
            InternalNote = "Created via API"
        };
        
        ExpenseResponse respone = ToResponse(_expenseses.Add(expense));
        return (respone, null);
    }

    public bool Delete(int id)
    {
        return _expenseses.Delete(id);
    }
    
    private static ExpenseResponse ToResponse(Expense expense)
    {
        return new ExpenseResponse()
        {
            Id = expense.Id,
            Title = expense.Title,
            Amount = expense.Amount,
            CreatedAtUtc = expense.CreatedAtUtc
        };
    }
}