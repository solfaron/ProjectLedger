using ProjectLedger.api.Domain;
using ProjectLedger.api.Models;

namespace ProjectLedger.api.Services;

public class ExpensesService
{
    private static readonly ExpensesRepo _expenses = new();

    public List<Expense> GetAll()
    {
        var result = _expenses.GetAll();
        
    }
    
    public Expense ToExpense()
}