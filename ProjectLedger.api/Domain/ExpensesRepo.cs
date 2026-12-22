using ProjectLedger.api.Models;

namespace ProjectLedger.api.Domain;

public class ExpensesRepo
{
    private static readonly List<Expense> _repo = new();
    private static int _idCounter = 1;

    public List<Expense> GetAll()
    {
        return _repo.ToList();
    }

    public Expense? GetById(int id)
    {
        Expense expense = _repo.Where(e => e.Id == id).FirstOrDefault();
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
        Expense expense = _repo.FirstOrDefault(e => e.Id == id);
        return _repo.Remove(expense);
    }

}