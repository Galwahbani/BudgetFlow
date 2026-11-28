using BudgetFlow.Domain;
using Microsoft.EntityFrameworkCore;

namespace BudgetFlow.Infrastructure;

/// <summary>
/// Maps BudgetFlow's domain entities to the SQLite database.
/// </summary>
public class BudgetFlowDbContext : DbContext
{
    public BudgetFlowDbContext(
        DbContextOptions<BudgetFlowDbContext> options)
        : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Budget> Budgets => Set<Budget>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var categories = modelBuilder.Entity<Category>();

        categories.ToTable("Categories", table =>
        {
            table.HasCheckConstraint("CK_Categories_Name",
                "length(trim(Name)) > 0");
            table.HasCheckConstraint("CK_Categories_Type",
                "Type IN (0, 1)");
            table.HasCheckConstraint("CK_Categories_IsPredefined",
                "IsPredefined IN (0, 1)");
        });

        categories.HasIndex(c => new { c.NameKey, c.Type })
            .IsUnique();

        categories.HasData(
            Seed(1, "Gehalt", TransactionType.Income),
            Seed(2, "Sozialleistungen", TransactionType.Income),
            Seed(3, "Sonstige Einnahmen", TransactionType.Income),
            Seed(4, "Wohnen", TransactionType.Expense),
            Seed(5, "Lebensmittel", TransactionType.Expense),
            Seed(6, "Mobilität", TransactionType.Expense),
            Seed(7, "Gesundheit", TransactionType.Expense),
            Seed(8, "Freizeit", TransactionType.Expense),
            Seed(9, "Sonstige Ausgaben", TransactionType.Expense)
        );

        var transactions = modelBuilder.Entity<Transaction>();

        transactions.ToTable("Transactions", table =>
        {
            table.HasCheckConstraint("CK_Transactions_Amount",
                "AmountCents > 0");
        });

        transactions.Ignore(t => t.Type);

        transactions.HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        transactions.HasIndex(t => t.Date);

        var budgets = modelBuilder.Entity<Budget>();

        budgets.ToTable("Budgets", table =>
        {
            table.HasCheckConstraint("CK_Budgets_Limit",
                "LimitCents > 0");
        });

        budgets.HasOne(b => b.Category)
            .WithMany()
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        budgets.HasIndex(b => new { b.CategoryId, b.Month })
            .IsUnique()
            .HasFilter("CategoryId IS NOT NULL")
            .HasDatabaseName("UX_Budgets_Category_Month");

        budgets.HasIndex(b => b.Month)
            .IsUnique()
            .HasFilter("CategoryId IS NULL")
            .HasDatabaseName("UX_Budgets_Total_Month");
    }

    private static object Seed(int id, string name, TransactionType type)
    {
        return new
        {
            Id = id,
            Name = name,
            NameKey = name.ToUpperInvariant(),
            Type = type,
            IsPredefined = true
        };
    }
}
