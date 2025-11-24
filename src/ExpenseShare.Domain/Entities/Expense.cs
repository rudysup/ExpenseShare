using System;

namespace ExpenseShare.Domain.Entities;

public class Expense
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; private set; } = null!;
    public decimal Amount { get; private set; }
    public Guid PaidByUserId { get; private set; }
    public string PaidByUserName { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // EF Core needs parameterless constructor
    private Expense() { }

    public static Expense Create(string title, decimal amount, Guid paidByUserId, string paidByUserName)
    {
        return new Expense
        {
            Title = title,
            Amount = amount,
            PaidByUserId = paidByUserId,
            PaidByUserName = paidByUserName
        };
    }
}