using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSavingsGoals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SavingsGoals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TargetCents = table.Column<long>(type: "INTEGER", nullable: false),
                    InitialCents = table.Column<long>(type: "INTEGER", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    TargetDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    RateCents = table.Column<long>(type: "INTEGER", nullable: false),
                    Frequency = table.Column<int>(type: "INTEGER", nullable: false),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavingsGoals", x => x.Id);
                    table.CheckConstraint("CK_SavingsGoals_Frequency", "Frequency IN (0, 1)");
                    table.CheckConstraint("CK_SavingsGoals_Initial", "InitialCents >= 0");
                    table.CheckConstraint("CK_SavingsGoals_Name", "length(trim(Name)) BETWEEN 1 AND 100");
                    table.CheckConstraint("CK_SavingsGoals_Priority", "Priority BETWEEN 1 AND 999");
                    table.CheckConstraint("CK_SavingsGoals_Rate", "RateCents >= 0");
                    table.CheckConstraint("CK_SavingsGoals_Target", "TargetCents > 0");
                    table.CheckConstraint("CK_SavingsGoals_TargetDate", "TargetDate IS NULL OR TargetDate >= StartDate");
                });

            migrationBuilder.CreateTable(
                name: "SavingsContributions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SavingsGoalId = table.Column<int>(type: "INTEGER", nullable: false),
                    AmountCents = table.Column<long>(type: "INTEGER", nullable: false),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavingsContributions", x => x.Id);
                    table.CheckConstraint("CK_SavingsContributions_Amount", "AmountCents > 0");
                    table.ForeignKey(
                        name: "FK_SavingsContributions_SavingsGoals_SavingsGoalId",
                        column: x => x.SavingsGoalId,
                        principalTable: "SavingsGoals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SavingsContributions_SavingsGoalId_Date",
                table: "SavingsContributions",
                columns: new[] { "SavingsGoalId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_SavingsGoals_Priority",
                table: "SavingsGoals",
                column: "Priority");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavingsContributions");

            migrationBuilder.DropTable(
                name: "SavingsGoals");
        }
    }
}
