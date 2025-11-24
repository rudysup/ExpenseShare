using ExpenseShare.Application.Abstractions;
using MediatR;

namespace ExpenseShare.Application.Expenses
{
    public class GetExpensesQueryHandler : IRequestHandler<GetExpensesQuery, List<ExpenseDto>>
    {
        private readonly IExpenseRepository _repository;

        public GetExpensesQueryHandler(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ExpenseDto>> Handle(GetExpensesQuery request, CancellationToken cancellationToken)
        {
            var expenses = await _repository.GetAllAsync();
            return expenses.Select(e => new ExpenseDto
            {
                Id = e.Id,
                Title = e.Title,
                Amount = e.Amount,
                PaidByUserName = e.PaidByUserName,
                CreatedAt = e.CreatedAt
            }).ToList();
        }
    }
}