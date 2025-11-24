using ExpenseShare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseShare.Infrastructure.Persistence;

public class ExpenseShareDbContext : DbContext
{
    public ExpenseShareDbContext(DbContextOptions<ExpenseShareDbContext> options)
        : base(options)
    {
    }

    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Expense>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.PaidByUserName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });
    }
}