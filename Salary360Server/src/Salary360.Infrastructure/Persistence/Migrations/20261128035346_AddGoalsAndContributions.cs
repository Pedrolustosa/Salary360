using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salary360.Infrastructure.Persistence.Migrations;

public partial class AddGoalsAndContributions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Goals",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                TargetAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                InitialAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                StartYear = table.Column<int>(type: "INTEGER", nullable: false),
                StartMonth = table.Column<int>(type: "INTEGER", nullable: false),
                DeadlineYear = table.Column<int>(type: "INTEGER", nullable: false),
                DeadlineMonth = table.Column<int>(type: "INTEGER", nullable: false),
                ColorKey = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                IconKey = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                IsArchived = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Goals", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SalaryAllocations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                Year = table.Column<int>(type: "INTEGER", nullable: false),
                Month = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalaryAllocations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "GoalContributions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                GoalId = table.Column<Guid>(type: "TEXT", nullable: false),
                Kind = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Amount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Year = table.Column<int>(type: "INTEGER", nullable: false),
                Month = table.Column<int>(type: "INTEGER", nullable: false),
                Note = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GoalContributions", x => x.Id);
                table.ForeignKey(
                    name: "FK_GoalContributions_Goals_GoalId",
                    column: x => x.GoalId,
                    principalTable: "Goals",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AllocationLines",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                SalaryAllocationId = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Amount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                GoalId = table.Column<Guid>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AllocationLines", x => x.Id);
                table.ForeignKey(
                    name: "FK_AllocationLines_Goals_GoalId",
                    column: x => x.GoalId,
                    principalTable: "Goals",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_AllocationLines_SalaryAllocations_SalaryAllocationId",
                    column: x => x.SalaryAllocationId,
                    principalTable: "SalaryAllocations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AllocationLines_GoalId",
            table: "AllocationLines",
            column: "GoalId");

        migrationBuilder.CreateIndex(
            name: "IX_AllocationLines_SalaryAllocationId",
            table: "AllocationLines",
            column: "SalaryAllocationId");

        migrationBuilder.CreateIndex(
            name: "IX_GoalContributions_GoalId_Year_Month",
            table: "GoalContributions",
            columns: new[] { "GoalId", "Year", "Month" });

        migrationBuilder.CreateIndex(
            name: "IX_Goals_UserId",
            table: "Goals",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Goals_UserId_IsArchived",
            table: "Goals",
            columns: new[] { "UserId", "IsArchived" });

        migrationBuilder.CreateIndex(
            name: "IX_SalaryAllocations_UserId",
            table: "SalaryAllocations",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_SalaryAllocations_UserId_Year_Month",
            table: "SalaryAllocations",
            columns: new[] { "UserId", "Year", "Month" },
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "AllocationLines");
        migrationBuilder.DropTable(name: "GoalContributions");
        migrationBuilder.DropTable(name: "SalaryAllocations");
        migrationBuilder.DropTable(name: "Goals");
    }
}
