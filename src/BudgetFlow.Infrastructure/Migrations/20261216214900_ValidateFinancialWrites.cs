using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetFlow.Infrastructure.Migrations;

public partial class ValidateFinancialWrites : Migration
{
    // SQLite's INTEGER affinity alone permits fractional values. Guard new writes
    // without rebuilding the tables or rounding values already stored by users.
    private static readonly (string Table, string Invalid)[] Rules =
    [
        ("Transactions", "typeof(NEW.AmountCents) <> 'integer'"),
        ("SavingsContributions", "typeof(NEW.AmountCents) <> 'integer'"),
        ("SavingsGoals", """
            typeof(NEW.TargetCents) <> 'integer'
            OR typeof(NEW.InitialCents) <> 'integer'
            OR typeof(NEW.RateCents) <> 'integer'
            """),
        ("Budgets", """
            typeof(NEW.LimitCents) <> 'integer'
            OR NEW.Month NOT BETWEEN '0001-01-01' AND '9999-12-01'
            OR date(NEW.Month, 'start of month') IS NOT NEW.Month
            OR (NEW.CategoryId IS NOT NULL AND NOT EXISTS (
                SELECT 1 FROM Categories WHERE Id = NEW.CategoryId AND Type = 1
            ))
            """)
    ];

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var (table, invalid) in Rules)
        {
            foreach (var operation in new[] { "INSERT", "UPDATE" })
            {
                migrationBuilder.Sql($"""
                    CREATE TRIGGER Validate_{table}_{operation}
                    BEFORE {operation} ON {table}
                    WHEN {invalid}
                    BEGIN
                        SELECT RAISE(ABORT, 'Invalid financial value in {table}');
                    END;
                    """);
            }
        }

        migrationBuilder.Sql("""
            CREATE TRIGGER Validate_BudgetCategoryType
            BEFORE UPDATE OF Type ON Categories
            WHEN NEW.Type <> 1 AND EXISTS (SELECT 1 FROM Budgets WHERE CategoryId = OLD.Id)
            BEGIN
                SELECT RAISE(ABORT, 'Budgets require expense categories');
            END;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TRIGGER Validate_BudgetCategoryType;");
        foreach (var (table, _) in Rules)
        {
            migrationBuilder.Sql($"DROP TRIGGER Validate_{table}_UPDATE;");
            migrationBuilder.Sql($"DROP TRIGGER Validate_{table}_INSERT;");
        }
    }
}
