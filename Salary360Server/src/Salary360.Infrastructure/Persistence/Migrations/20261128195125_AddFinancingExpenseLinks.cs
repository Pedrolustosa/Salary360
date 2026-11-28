using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salary360.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFinancingExpenseLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "FinancingPlanId",
                table: "Expenses",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InstallmentNumber",
                table: "Expenses",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_FinancingPlanId_InstallmentNumber",
                table: "Expenses",
                columns: new[] { "FinancingPlanId", "InstallmentNumber" });

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_FinancingPlans_FinancingPlanId",
                table: "Expenses",
                column: "FinancingPlanId",
                principalTable: "FinancingPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_FinancingPlans_FinancingPlanId",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_FinancingPlanId_InstallmentNumber",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "FinancingPlanId",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "InstallmentNumber",
                table: "Expenses");
        }
    }
}
