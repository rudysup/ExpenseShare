using Dapper;
using ExpenseShare.Application.Abstractions;
using ExpenseShare.Domain.Entities;
using System.Data.SqlClient;

namespace ExpenseShare.Infrastructure.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=ExpenseShare;Trusted_Connection=True;Encrypt=false;";

    public async Task AddAsync(Expense expense)
    {
        const string sql = """
            INSERT INTO Expenses 
                (Id, Title, Amount, PaidByUserId, PaidByUserName, CreatedAt)
            VALUES 
                (@Id, @Title, @Amount, @PaidByUserId, @PaidByUserName, @CreatedAt)
            """;

        using var connection = new SqlConnection(ConnectionString);
        await connection.ExecuteAsync(sql, expense);
    }

    public async Task<IEnumerable<Expense>> GetAllAsync()
    {
        const string sql = """
            SELECT Id, Title, Amount, PaidByUserId, PaidByUserName, CreatedAt
            FROM Expenses
            ORDER BY CreatedAt DESC
            """;

        using var connection = new SqlConnection(ConnectionString);
        return await connection.QueryAsync<Expense>(sql);
    }
}