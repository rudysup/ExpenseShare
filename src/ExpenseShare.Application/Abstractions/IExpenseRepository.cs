using ExpenseShare.Domain.Entities;

namespace ExpenseShare.Application.Abstractions;

public interface IExpenseRepository
{
    Task AddAsync(Expense expense);
    Task<IEnumerable<Expense>> GetAllAsync();
}