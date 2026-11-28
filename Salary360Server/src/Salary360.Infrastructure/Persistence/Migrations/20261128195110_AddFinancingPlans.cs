using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salary360.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFinancingPlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinancingPlans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    AssetType = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    AssetValue = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    DownPayment = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    TermMonths = table.Column<int>(type: "INTEGER", nullable: false),
                    DownPaymentGoalId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    ContractedProposalId = table.Column<Guid>(type: "TEXT", nullable: true),
                    FirstInstallmentYear = table.Column<int>(type: "INTEGER", nullable: true),
                    FirstInstallmentMonth = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancingPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinancingPlans_Goals_DownPaymentGoalId",
                        column: x => x.DownPaymentGoalId,
                        principalTable: "Goals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "FinancingExtraPayments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PlanId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    Month = table.Column<int>(type: "INTEGER", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Effect = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancingExtraPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinancingExtraPayments_FinancingPlans_PlanId",
                        column: x => x.PlanId,
                        principalTable: "FinancingPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinancingProposals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PlanId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Institution = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    AmortizationSystem = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    RateKind = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    RatePercent = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    InsurancePercentPerMonth = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    MonthlyFee = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancingProposals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinancingProposals_FinancingPlans_PlanId",
                        column: x => x.PlanId,
                        principalTable: "FinancingPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinancingCosts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ProposalId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Financed = table.Column<bool>(type: "INTEGER", nullable: false),
                    CountsTowardCet = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancingCosts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinancingCosts_FinancingProposals_ProposalId",
                        column: x => x.ProposalId,
                        principalTable: "FinancingProposals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinancingCosts_ProposalId",
                table: "FinancingCosts",
                column: "ProposalId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancingExtraPayments_PlanId",
                table: "FinancingExtraPayments",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancingExtraPayments_PlanId_Year_Month",
                table: "FinancingExtraPayments",
                columns: new[] { "PlanId", "Year", "Month" });

            migrationBuilder.CreateIndex(
                name: "IX_FinancingPlans_DownPaymentGoalId",
                table: "FinancingPlans",
                column: "DownPaymentGoalId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancingPlans_UserId",
                table: "FinancingPlans",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancingProposals_PlanId",
                table: "FinancingProposals",
                column: "PlanId");

            migrationBuilder.CreateIndex(
                name: "IX_FinancingProposals_PlanId_Institution",
                table: "FinancingProposals",
                columns: new[] { "PlanId", "Institution" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinancingCosts");

            migrationBuilder.DropTable(
                name: "FinancingExtraPayments");

            migrationBuilder.DropTable(
                name: "FinancingProposals");

            migrationBuilder.DropTable(
                name: "FinancingPlans");
        }
    }
}
