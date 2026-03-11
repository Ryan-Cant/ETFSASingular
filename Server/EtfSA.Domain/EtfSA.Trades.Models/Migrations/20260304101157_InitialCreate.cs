using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EtfSA.Trades.Models.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    CartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PortfolioId = table.Column<int>(type: "int", nullable: false),
                    SourceOfFundsId = table.Column<int>(type: "int", nullable: true),
                    SourceOfFundsDescription = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    InvestmentType = table.Column<int>(type: "int", nullable: false),
                    PaymentMethodId = table.Column<int>(type: "int", nullable: false),
                    DebitOrderDay = table.Column<int>(type: "int", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.CartId);
                });

            migrationBuilder.CreateTable(
                name: "RecurringTradeRequests",
                columns: table => new
                {
                    RecurringTradeRequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PortfolioId = table.Column<int>(type: "int", nullable: false),
                    DebitOrderFrequencyId = table.Column<int>(type: "int", nullable: false),
                    EscalationPercentage = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    DebitOrderDay = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SubmittedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelSubmittedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringTradeRequests", x => x.RecurringTradeRequestId);
                });

            migrationBuilder.CreateTable(
                name: "TradeBatches",
                columns: table => new
                {
                    TradeBatchId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PortfolioId = table.Column<int>(type: "int", nullable: false),
                    TradeTypeId = table.Column<int>(type: "int", nullable: false),
                    PaymentMethodId = table.Column<int>(type: "int", nullable: true),
                    SubmittedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CancelledDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelledReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FailedSubmissionCount = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeBatches", x => x.TradeBatchId);
                });

            migrationBuilder.CreateTable(
                name: "CartDetails",
                columns: table => new
                {
                    CartDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    InstrumentId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartDetails", x => x.CartDetailId);
                    table.ForeignKey(
                        name: "FK_CartDetails_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "CartId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecurringTradeRequestDetails",
                columns: table => new
                {
                    RecurringTradeRequestDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecurringTradeRequestId = table.Column<int>(type: "int", nullable: false),
                    InstrumentId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecurringTradeRequestDetails", x => x.RecurringTradeRequestDetailId);
                    table.ForeignKey(
                        name: "FK_RecurringTradeRequestDetails_RecurringTradeRequests_RecurringTradeRequestId",
                        column: x => x.RecurringTradeRequestId,
                        principalTable: "RecurringTradeRequests",
                        principalColumn: "RecurringTradeRequestId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TradeRequests",
                columns: table => new
                {
                    TradeRequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TradeBatchId = table.Column<int>(type: "int", nullable: false),
                    InstrumentId = table.Column<int>(type: "int", nullable: false),
                    RequestDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoOfUnits = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    SubmittedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelledDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelledReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SelfLink = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SourceOfFundsId = table.Column<int>(type: "int", nullable: true),
                    SourceOfFundsAdditionalInfo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeRequests", x => x.TradeRequestId);
                    table.ForeignKey(
                        name: "FK_TradeRequests_TradeBatches_TradeBatchId",
                        column: x => x.TradeBatchId,
                        principalTable: "TradeBatches",
                        principalColumn: "TradeBatchId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartDetails_CartId",
                table: "CartDetails",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_PortfolioId",
                table: "Carts",
                column: "PortfolioId");

            migrationBuilder.CreateIndex(
                name: "IX_RecurringTradeRequestDetails_RecurringTradeRequestId",
                table: "RecurringTradeRequestDetails",
                column: "RecurringTradeRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RecurringTradeRequests_DebitOrderFrequencyId",
                table: "RecurringTradeRequests",
                column: "DebitOrderFrequencyId");

            migrationBuilder.CreateIndex(
                name: "IX_RecurringTradeRequests_PortfolioId",
                table: "RecurringTradeRequests",
                column: "PortfolioId");

            migrationBuilder.CreateIndex(
                name: "IX_TradeBatches_CreatedDate",
                table: "TradeBatches",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_TradeBatches_PortfolioId_TradeTypeId",
                table: "TradeBatches",
                columns: new[] { "PortfolioId", "TradeTypeId" });

            migrationBuilder.CreateIndex(
                name: "IX_TradeRequests_InstrumentId",
                table: "TradeRequests",
                column: "InstrumentId");

            migrationBuilder.CreateIndex(
                name: "IX_TradeRequests_RequestDateTime",
                table: "TradeRequests",
                column: "RequestDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_TradeRequests_TradeBatchId",
                table: "TradeRequests",
                column: "TradeBatchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartDetails");

            migrationBuilder.DropTable(
                name: "RecurringTradeRequestDetails");

            migrationBuilder.DropTable(
                name: "TradeRequests");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "RecurringTradeRequests");

            migrationBuilder.DropTable(
                name: "TradeBatches");
        }
    }
}
