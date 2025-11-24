using MediatR;

namespace ExpenseShare.Application.Expenses
{
    public class GetExpensesQuery : IRequest<List<ExpenseDto>> { }
}