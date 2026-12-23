using ProjectLedger.api.Models;

namespace ProjectLedger.api.Interfaces;

public interface IExpensesRepo
{
    public List<Expense> GetAll();
    public Expense? GetById(int id);
    public Expense Add(Expense expense);
    public bool Delete(int id);
} 