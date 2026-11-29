using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salary360.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInvestments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "InvestmentId",
                table: "AllocationLines",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Investments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Institution = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    ColorKey = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    IconKey = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsArchived = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Investments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InvestmentMovements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    InvestmentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    Month = table.Column<int>(type: "INTEGER", nullable: false),
                    Note = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestmentMovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestmentMovements_Investments_InvestmentId",
                        column: x => x.InvestmentId,
                        principalTable: "Investments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InvestmentValuations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    InvestmentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    Month = table.Column<int>(type: "INTEGER", nullable: false),
                    MarketValue = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestmentValuations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestmentValuations_Investments_InvestmentId",
                        column: x => x.InvestmentId,
                        principalTable: "Investments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AllocationLines_InvestmentId",
                table: "AllocationLines",
                column: "InvestmentId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestmentMovements_InvestmentId_Year_Month",
                table: "InvestmentMovements",
                columns: new[] { "InvestmentId", "Year", "Month" });

            migrationBuilder.CreateIndex(
                name: "IX_Investments_UserId",
                table: "Investments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Investments_UserId_IsArchived",
                table: "Investments",
                columns: new[] { "UserId", "IsArchived" });

            migrationBuilder.CreateIndex(
                name: "IX_InvestmentValuations_InvestmentId_Year_Month",
                table: "InvestmentValuations",
                columns: new[] { "InvestmentId", "Year", "Month" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AllocationLines_Investments_InvestmentId",
                table: "AllocationLines",
                column: "InvestmentId",
                principalTable: "Investments",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AllocationLines_Investments_InvestmentId",
                table: "AllocationLines");

            migrationBuilder.DropTable(
                name: "InvestmentMovements");

            migrationBuilder.DropTable(
                name: "InvestmentValuations");

            migrationBuilder.DropTable(
                name: "Investments");

            migrationBuilder.DropIndex(
                name: "IX_AllocationLines_InvestmentId",
                table: "AllocationLines");

            migrationBuilder.DropColumn(
                name: "InvestmentId",
                table: "AllocationLines");
        }
    }
}
