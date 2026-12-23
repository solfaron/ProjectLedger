using ProjectLedger.api.Dtos;

namespace ProjectLedger.api.Interfaces;

public interface IExpensesService
{
    public List<ExpenseResponse> GetAll();
    public ExpenseResponse? GetById(int id);
    public (ExpenseResponse? response, string? error) Create(CreateExpenseRequest request);
    public bool Delete(int id);
} 
