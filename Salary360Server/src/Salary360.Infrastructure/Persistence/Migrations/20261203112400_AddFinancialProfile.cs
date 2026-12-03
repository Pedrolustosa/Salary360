using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salary360.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFinancialProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoryBudgetGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Group = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryBudgetGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryBudgetGroups_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategoryBudgetGroups_ExpenseCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ExpenseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinancialProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    EmergencyReserveMonths = table.Column<int>(type: "INTEGER", nullable: false),
                    TargetSavingsRatePercent = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    AllocationModel = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    NeedsPercent = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    WantsPercent = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    FuturePercent = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    SalaryPayday = table.Column<int>(type: "INTEGER", nullable: false),
                    DefaultSimulatorHorizonMonths = table.Column<int>(type: "INTEGER", nullable: false),
                    DefaultInvestmentAnnualRatePercent = table.Column<decimal>(type: "TEXT", precision: 6, scale: 2, nullable: true),
                    PrivacyMode = table.Column<bool>(type: "INTEGER", nullable: false),
                    DefaultDashboardMonths = table.Column<int>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    EmergencyGoalId = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinancialProfiles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinancialProfiles_Goals_EmergencyGoalId",
                        column: x => x.EmergencyGoalId,
                        principalTable: "Goals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategoryBudgetGroups_CategoryId",
                table: "CategoryBudgetGroups",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryBudgetGroups_UserId_CategoryId",
                table: "CategoryBudgetGroups",
                columns: new[] { "UserId", "CategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinancialProfiles_EmergencyGoalId",
                table: "FinancialProfiles",
                column: "EmergencyGoalId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancialProfiles_UserId",
                table: "FinancialProfiles",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CategoryBudgetGroups");

            migrationBuilder.DropTable(
                name: "FinancialProfiles");
        }
    }
}
