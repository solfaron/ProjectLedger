using ProjectLedger.api.Interfaces;
using ProjectLedger.api.Models;

namespace ProjectLedger.api.Domain;

public class ExpensesRepo : IExpensesRepo
{
    private readonly List<Expense> _repo = new();
    private int _idCounter = 1; //not static because in Program.cs we declare ExpenseRepo as singleton

    public List<Expense> GetAll()
    {
        return _repo.ToList();
    }

    public Expense? GetById(int id)
    {
        Expense? expense = _repo.FirstOrDefault(e => e.Id == id);
        return expense;
    }

    public Expense Add(Expense expense)
    {
        expense.Id = _idCounter++;
        _repo.Add(expense);
        return expense;
    }

    public bool Delete(int id)
    {
        Expense? expense = _repo.FirstOrDefault(e => e.Id == id);
        return expense != null && _repo.Remove(expense);
    }

}