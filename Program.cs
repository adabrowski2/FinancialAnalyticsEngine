using Microsoft.EntityFrameworkCore;
using FinancialAnalyticsEngine.Application.Services;
using FinancialAnalyticsEngine.Domain;
using FinancialAnalyticsEngine.Infrastructure.Persistence;
using FinancialAnalyticsEngine.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Connection String do MS SQL Server (LocalDB lub instancji lokalnej)
string connectionString = "Server=(localdb)\\mssqllocaldb;Database=FinancialAnalyticsDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;";

// Alternative dla pełnej instancji SQL Server z SSMS (jeśli używasz np. Server=localhost lub Server=.)
// string connectionString = "Server=localhost;Database=FinancialAnalyticsDb;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, b => b.MigrationsAssembly("FinancialAnalyticsEngine.Infrastructure")));

// Zamiana repozytorium na obsługujące bazę danych EF Core
builder.Services.AddScoped<IFinancialAssetRepository, EfFinancialAssetRepository>();
builder.Services.AddScoped<FinancialAssetService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
