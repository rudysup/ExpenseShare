using ExpenseShare.Application.Expenses;
using ExpenseShare.Infrastructure.Persistence;
using ExpenseShare.Infrastructure.Repositories;
using ExpenseShare.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// FORCE PORT 5000
builder.WebHost.UseUrls("http://localhost:5000");

// CORS — ALLOW EVERYTHING FOR DEV
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<ExpenseShareDbContext>(opt =>
    opt.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ExpenseShare;Trusted_Connection=true;Encrypt=false"));

builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateExpenseCommand).Assembly));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAll");   // ← THIS IS THE KEY

app.UseSwagger();
app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpenseShareDbContext>();
    db.Database.EnsureCreated();
}

app.MapPost("/api/expenses", async (CreateExpenseCommand cmd, IMediator m) =>
    Results.Created($"/api/expenses/{await m.Send(cmd)}", null))
   .WithOpenApi();

app.MapGet("/", () => Results.Json(new { 
    Message = "ExpenseShare API v1 – Clean Architecture .NET 8 + Dapper + MediatR", 
    Endpoints = new[] { "/api/expenses (POST)", "/api/expenses (GET)", "/swagger" } 
}));

app.Run();