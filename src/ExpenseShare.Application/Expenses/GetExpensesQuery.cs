using MediatR;
using ExpenseShare.Application.Abstractions;  // ← THIS LINE FIXED
using ExpenseShare.Domain.Entities;

namespace ExpenseShare.Application.Expenses;

public record GetExpensesQuery : IRequest<IEnumerable<ExpenseDto>>;

public record ExpenseDto(
    Guid Id,
    string Title,
    decimal Amount,
    string PaidByUserName,
    DateTime CreatedAt);

public class GetExpensesQueryHandler : IRequestHandler<GetExpensesQuery, IEnumerable<ExpenseDto>>
{
    private readonly IExpenseRepository _repository;

    public GetExpensesQueryHandler(IExpenseRepository repository)
        => _repository = repository;

    public async Task<IEnumerable<ExpenseDto>> Handle(GetExpensesQuery request, CancellationToken cancellationToken)
    {
        var expenses = await _repository.GetAllAsync();

        return expenses.Select(e => new ExpenseDto(
            e.Id,
            e.Title,
            e.Amount,
            e.PaidByUserName,
            e.CreatedAt));
    }
}