using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BudgetFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    NameKey = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    IsPredefined = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                    table.CheckConstraint("CK_Categories_IsPredefined", "IsPredefined IN (0, 1)");
                    table.CheckConstraint("CK_Categories_Name", "length(trim(Name)) > 0");
                    table.CheckConstraint("CK_Categories_Type", "Type IN (0, 1)");
                });

            migrationBuilder.CreateTable(
                name: "Budgets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Month = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    LimitCents = table.Column<long>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Budgets", x => x.Id);
                    table.CheckConstraint("CK_Budgets_Limit", "LimitCents > 0");
                    table.ForeignKey(
                        name: "FK_Budgets_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AmountCents = table.Column<long>(type: "INTEGER", nullable: false),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.CheckConstraint("CK_Transactions_Amount", "AmountCents > 0");
                    table.ForeignKey(
                        name: "FK_Transactions_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "IsPredefined", "Name", "NameKey", "Type" },
                values: new object[,]
                {
                    { 1, true, "Gehalt", "GEHALT", 0 },
                    { 2, true, "Sozialleistungen", "SOZIALLEISTUNGEN", 0 },
                    { 3, true, "Sonstige Einnahmen", "SONSTIGE EINNAHMEN", 0 },
                    { 4, true, "Wohnen", "WOHNEN", 1 },
                    { 5, true, "Lebensmittel", "LEBENSMITTEL", 1 },
                    { 6, true, "Mobilität", "MOBILITÄT", 1 },
                    { 7, true, "Gesundheit", "GESUNDHEIT", 1 },
                    { 8, true, "Freizeit", "FREIZEIT", 1 },
                    { 9, true, "Sonstige Ausgaben", "SONSTIGE AUSGABEN", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "UX_Budgets_Category_Month",
                table: "Budgets",
                columns: new[] { "CategoryId", "Month" },
                unique: true,
                filter: "CategoryId IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Budgets_Total_Month",
                table: "Budgets",
                column: "Month",
                unique: true,
                filter: "CategoryId IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_NameKey_Type",
                table: "Categories",
                columns: new[] { "NameKey", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CategoryId",
                table: "Transactions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_Date",
                table: "Transactions",
                column: "Date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Budgets");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
