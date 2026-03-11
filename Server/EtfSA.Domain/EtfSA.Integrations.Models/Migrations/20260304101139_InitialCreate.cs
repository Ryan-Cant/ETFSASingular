using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EtfSA.Integrations.Models.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GlobalApiLogs",
                columns: table => new
                {
                    GlobalApiLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InputJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OutputJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalApiLogs", x => x.GlobalApiLogId);
                });

            migrationBuilder.CreateTable(
                name: "HyphenVerifications",
                columns: table => new
                {
                    HyphenVerificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorBankDetailId = table.Column<int>(type: "int", nullable: true),
                    AccountHolderRelationship = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Bank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BranchCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AccountType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AccountNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    BankAccountName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    MaidenSurname = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    IdNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    RequestSentDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HyphenReference = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ResponseDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AccountExists = table.Column<bool>(type: "bit", nullable: true),
                    AccountIdMatch = table.Column<bool>(type: "bit", nullable: true),
                    InitialsMatch = table.Column<bool>(type: "bit", nullable: true),
                    SurnameNameMatch = table.Column<bool>(type: "bit", nullable: true),
                    AccountOpen = table.Column<bool>(type: "bit", nullable: true),
                    AccountAcceptsCredits = table.Column<bool>(type: "bit", nullable: true),
                    AccountAcceptsDebits = table.Column<bool>(type: "bit", nullable: true),
                    AccountOpenGreaterThreeMonths = table.Column<bool>(type: "bit", nullable: true),
                    ResultCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ResultMessage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CellphoneNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsCellphoneNoValid = table.Column<bool>(type: "bit", nullable: true),
                    IsEmailAddressValid = table.Column<bool>(type: "bit", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HyphenVerifications", x => x.HyphenVerificationId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HyphenVerifications_InvestorBankDetailId",
                table: "HyphenVerifications",
                column: "InvestorBankDetailId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GlobalApiLogs");

            migrationBuilder.DropTable(
                name: "HyphenVerifications");
        }
    }
}
