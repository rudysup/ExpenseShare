using ExpenseShare.Application.Expenses;
using ExpenseShare.Infrastructure.Persistence;
using ExpenseShare.Infrastructure.Repositories;
using ExpenseShare.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// CORS – Allow Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("Dev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Database
builder.Services.AddDbContext<ExpenseShareDbContext>(options =>
    options.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=ExpenseShare;Trusted_Connection=true;Encrypt=false;"));

// DI
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateExpenseCommand).Assembly));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Force port 5000
builder.WebHost.UseUrls("http://localhost:5000");

var app = builder.Build();

// CORS
app.UseCors("Dev");

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/debug", async (IMediator m) =>
{
    var data = await m.Send(new GetExpensesQuery());
    return Results.Json(new { count = data.Count, expenses = data });
});

// BEAUTIFUL ROOT PAGE – NO MORE 404
app.MapGet("/", () => Results.Text(@"
<!DOCTYPE html>
<html>
<head>
    <title>ExpenseShare API v1</title>
    <style>
        body {font-family: Arial; text-align: center; margin-top: 100px; background: #f8f9fa;}
        h1 {color: #2c3e50;}
        a {color: #007bff; font-size: 20px; margin: 0 15px; text-decoration: none;}
        a:hover {text-decoration: underline;}
    </style>
</head>
<body>
    <h1>ExpenseShare API v1</h1>
    <p>API is <strong style='color:green'>running perfectly</strong> on http://localhost:5000</p>
    <p>
        <a href='/swagger'>Swagger UI</a> • 
        <a href='/api/expenses'>GET /api/expenses</a>
    </p>
</body>
</html>
", "text/html"));

// CREATE DB + TABLE
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpenseShareDbContext>();
    db.Database.EnsureCreated();
}

// ENDPOINTS
app.MapPost("/api/expenses", async (CreateExpenseCommand cmd, IMediator m) =>
    Results.Created($"/api/expenses/{await m.Send(cmd)}", null))
    .WithOpenApi();

app.MapGet("/api/expenses", async (IMediator m) =>
    Results.Ok(await m.Send(new GetExpensesQuery())))
    .WithOpenApi();

app.Run();