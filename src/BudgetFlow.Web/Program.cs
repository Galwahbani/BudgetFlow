using BudgetFlow.Application;
using BudgetFlow.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Register local SQLite persistence.
var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = Path.Combine(
        builder.Environment.ContentRootPath, "budgetflow.db"),
    ForeignKeys = true
}.ToString();

builder.Services.AddDbContext<BudgetFlowDbContext>(options =>
    options.UseSqlite(connectionString));

// Authentication data is stored separately from financial data.
var accountConnectionString = new SqliteConnectionStringBuilder
{
    DataSource = Path.Combine(
        builder.Environment.ContentRootPath,
        "App_Data", "accounts.db"),
    ForeignKeys = true
}.ToString();

builder.Services.AddDbContext<AccountDbContext>(options =>
    options.UseSqlite(accountConnectionString));

builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IBudgetRepository, BudgetRepository>();
builder.Services.AddScoped<ISavingsGoalRepository, SavingsGoalRepository>();

// Register application services.
builder.Services.AddScoped<TransactionService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<OverviewService>();
builder.Services.AddScoped<ForecastService>();
builder.Services.AddScoped<BudgetService>();
builder.Services.AddScoped<SavingsGoalService>();



var app = builder.Build();

// Apply existing database migrations at startup.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<BudgetFlowDbContext>();

    await dbContext.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
