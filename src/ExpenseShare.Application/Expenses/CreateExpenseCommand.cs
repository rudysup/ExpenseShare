using MediatR;
using ExpenseShare.Application.Abstractions;  // ← THIS LINE FIXED
using ExpenseShare.Domain.Entities;

namespace ExpenseShare.Application.Expenses;

public record CreateExpenseCommand(
    string Title,
    decimal Amount,
    Guid PaidByUserId,
    string PaidByUserName) : IRequest<Guid>;

public class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, Guid>
{
    private readonly IExpenseRepository _repository;

    public CreateExpenseCommandHandler(IExpenseRepository repository)
        => _repository = repository;

    public async Task<Guid> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = Expense.Create(
            request.Title,
            request.Amount,
            request.PaidByUserId,
            request.PaidByUserName);

        await _repository.AddAsync(expense);

        return expense.Id;
    }
}