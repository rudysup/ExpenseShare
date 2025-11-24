namespace ExpenseShare.Application.Expenses
{
    public class ExpenseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaidByUserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}