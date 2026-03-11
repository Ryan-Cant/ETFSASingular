using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EtfSA.Investors.Models.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CallType",
                columns: table => new
                {
                    CallTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CallTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CallType", x => x.CallTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Investors",
                columns: table => new
                {
                    InvestorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorTypeId = table.Column<int>(type: "int", nullable: false),
                    InvestorStatusId = table.Column<int>(type: "int", nullable: false),
                    FirstNames = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    IDNumber = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    PassportNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ForeignTaxNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TelephoneNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CellphoneNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    FaxNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AddressLine1 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AddressLine2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProvinceId = table.Column<int>(type: "int", nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    InvestorSourceId = table.Column<int>(type: "int", nullable: true),
                    RiaInvestor = table.Column<bool>(type: "bit", nullable: false),
                    SourceOfFunds = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SourceOfWealth = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OTP = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    OTPExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OTPCommunicationPreferenceTypeID = table.Column<int>(type: "int", nullable: true),
                    OTPLockoutTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FailedCount = table.Column<int>(type: "int", nullable: false),
                    FicaVerified = table.Column<bool>(type: "bit", nullable: false),
                    FicaStatusIdIdentity = table.Column<int>(type: "int", nullable: true),
                    FicaStatusIdAddress = table.Column<int>(type: "int", nullable: true),
                    FicaStatusIdTaxNumber = table.Column<int>(type: "int", nullable: true),
                    ReadyToInvest = table.Column<bool>(type: "bit", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    Inactive = table.Column<bool>(type: "bit", nullable: false),
                    ExternalRegistrationId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Investors", x => x.InvestorId);
                    table.ForeignKey(
                        name: "FK_Investors_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "CountryId");
                    table.ForeignKey(
                        name: "FK_Investors_InvestorSources_InvestorSourceId",
                        column: x => x.InvestorSourceId,
                        principalTable: "InvestorSources",
                        principalColumn: "InvestorSourceId");
                    table.ForeignKey(
                        name: "FK_Investors_InvestorStatuses_InvestorStatusId",
                        column: x => x.InvestorStatusId,
                        principalTable: "InvestorStatuses",
                        principalColumn: "InvestorStatusId");
                    table.ForeignKey(
                        name: "FK_Investors_InvestorTypes_InvestorTypeId",
                        column: x => x.InvestorTypeId,
                        principalTable: "InvestorTypes",
                        principalColumn: "InvestorTypeId");
                    table.ForeignKey(
                        name: "FK_Investors_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "ProvinceId");
                });

            migrationBuilder.CreateTable(
                name: "InvestorBankDetails",
                columns: table => new
                {
                    InvestorBankDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    BankId = table.Column<int>(type: "int", nullable: false),
                    AccountNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BankAccountTypeId = table.Column<int>(type: "int", nullable: false),
                    BranchCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AccountName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankDetailAuthorisedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OldInd = table.Column<bool>(type: "bit", nullable: false),
                    FailedMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TauBankOid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ThirdPartyIDNo = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorBankDetails", x => x.InvestorBankDetailId);
                    table.ForeignKey(
                        name: "FK_InvestorBankDetails_BankAccountTypes_BankAccountTypeId",
                        column: x => x.BankAccountTypeId,
                        principalTable: "BankAccountTypes",
                        principalColumn: "BankAccountTypeId");
                    table.ForeignKey(
                        name: "FK_InvestorBankDetails_Banks_BankId",
                        column: x => x.BankId,
                        principalTable: "Banks",
                        principalColumn: "BankId");
                    table.ForeignKey(
                        name: "FK_InvestorBankDetails_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InvestorChangeLogs",
                columns: table => new
                {
                    ChangeLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: true),
                    FieldChanged = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UserIDChanged = table.Column<int>(type: "int", nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserIDAuthorised = table.Column<int>(type: "int", nullable: true),
                    AuthDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorChangeLogs", x => x.ChangeLogId);
                    table.ForeignKey(
                        name: "FK_InvestorChangeLogs_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvestorDocuments",
                columns: table => new
                {
                    InvestorDocumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: true),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PortfolioTypeId = table.Column<int>(type: "int", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorDocuments", x => x.InvestorDocumentId);
                    table.ForeignKey(
                        name: "FK_InvestorDocuments_DocumentTypes_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "DocumentTypes",
                        principalColumn: "DocumentTypeId");
                    table.ForeignKey(
                        name: "FK_InvestorDocuments_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvestorDocuments_PortfolioTypes_PortfolioTypeId",
                        column: x => x.PortfolioTypeId,
                        principalTable: "PortfolioTypes",
                        principalColumn: "PortfolioTypeId");
                });

            migrationBuilder.CreateTable(
                name: "InvestorForeignTaxes",
                columns: table => new
                {
                    InvestorForeignTaxId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    TaxNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorForeignTaxes", x => x.InvestorForeignTaxId);
                    table.ForeignKey(
                        name: "FK_InvestorForeignTaxes_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "CountryId");
                    table.ForeignKey(
                        name: "FK_InvestorForeignTaxes_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InvestorHistories",
                columns: table => new
                {
                    InvestorHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Surname = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IDNo = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IDTypeId = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TaxNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    AddressLine1 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AddressLine2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AddressLine3 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Suburb = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProvinceId = table.Column<int>(type: "int", nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CellNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RequiresInvestmentAdvice = table.Column<bool>(type: "bit", nullable: true),
                    PassportCountryOfIssueId = table.Column<int>(type: "int", nullable: true),
                    CountryOfIssue = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UserIDChanged = table.Column<int>(type: "int", nullable: false),
                    UserIDAuthorised = table.Column<int>(type: "int", nullable: true),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AuthDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChangeStatus = table.Column<int>(type: "int", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorHistories", x => x.InvestorHistoryId);
                    table.ForeignKey(
                        name: "FK_InvestorHistories_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvestorHistories_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "ProvinceId");
                });

            migrationBuilder.CreateTable(
                name: "InvestorLinks",
                columns: table => new
                {
                    InvestorLinkId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    LinkedInvestorId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: true),
                    Capacity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InactiveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsAuthorisedPerson = table.Column<bool>(type: "bit", nullable: false),
                    IsMember = table.Column<bool>(type: "bit", nullable: false),
                    IsControllingMember = table.Column<bool>(type: "bit", nullable: false),
                    OwnershipPercentage = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorLinks", x => x.InvestorLinkId);
                    table.ForeignKey(
                        name: "FK_InvestorLinks_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvestorLinks_Investors_LinkedInvestorId",
                        column: x => x.LinkedInvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvestorOriginalLogs",
                columns: table => new
                {
                    OriginalLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IDNo = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TaxNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ProvinceId = table.Column<int>(type: "int", nullable: false),
                    AddressLine1 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AddressLine2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Suburb = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorOriginalLogs", x => x.OriginalLogId);
                    table.ForeignKey(
                        name: "FK_InvestorOriginalLogs_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvestorOriginalLogs_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "ProvinceId");
                });

            migrationBuilder.CreateTable(
                name: "InvestorStatusHistories",
                columns: table => new
                {
                    InvestorStatusHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    InvestorStatusId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorStatusHistories", x => x.InvestorStatusHistoryId);
                    table.ForeignKey(
                        name: "FK_InvestorStatusHistories_InvestorStatuses_InvestorStatusId",
                        column: x => x.InvestorStatusId,
                        principalTable: "InvestorStatuses",
                        principalColumn: "InvestorStatusId");
                    table.ForeignKey(
                        name: "FK_InvestorStatusHistories_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PoliticalSensitivities",
                columns: table => new
                {
                    PoliticalSensitivityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    AssociatedInd = table.Column<bool>(type: "bit", nullable: false),
                    Jurisdiction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Duration = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Year = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    Position = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoliticalSensitivities", x => x.PoliticalSensitivityId);
                    table.ForeignKey(
                        name: "FK_PoliticalSensitivities_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Portfolios",
                columns: table => new
                {
                    PortfolioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    PortfolioTypeId = table.Column<int>(type: "int", nullable: false),
                    PrimaryInd = table.Column<bool>(type: "bit", nullable: false),
                    TermsAcceptedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReinvestDividends = table.Column<bool>(type: "bit", nullable: false),
                    ContractCreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TauContractOid = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Portfolios", x => x.PortfolioId);
                    table.ForeignKey(
                        name: "FK_Portfolios_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Portfolios_PortfolioTypes_PortfolioTypeId",
                        column: x => x.PortfolioTypeId,
                        principalTable: "PortfolioTypes",
                        principalColumn: "PortfolioTypeId");
                });

            migrationBuilder.CreateTable(
                name: "UserComments",
                columns: table => new
                {
                    UserCommentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CallTypeId = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    CommentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserComments", x => x.UserCommentId);
                    table.ForeignKey(
                        name: "FK_UserComments_CallType_CallTypeId",
                        column: x => x.CallTypeId,
                        principalTable: "CallType",
                        principalColumn: "CallTypeId");
                    table.ForeignKey(
                        name: "FK_UserComments_Investors_InvestorId",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "InvestorId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InvestorBankDetailDocuments",
                columns: table => new
                {
                    InvestorBankDetailDocumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorBankDetailId = table.Column<int>(type: "int", nullable: false),
                    DocumentId = table.Column<int>(type: "int", nullable: true),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestorBankDetailDocuments", x => x.InvestorBankDetailDocumentId);
                    table.ForeignKey(
                        name: "FK_InvestorBankDetailDocuments_DocumentTypes_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "DocumentTypes",
                        principalColumn: "DocumentTypeId");
                    table.ForeignKey(
                        name: "FK_InvestorBankDetailDocuments_InvestorBankDetails_InvestorBankDetailId",
                        column: x => x.InvestorBankDetailId,
                        principalTable: "InvestorBankDetails",
                        principalColumn: "InvestorBankDetailId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CallType_CallTypeName",
                table: "CallType",
                column: "CallTypeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InvestorBankDetailDocuments_DocumentTypeId",
                table: "InvestorBankDetailDocuments",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorBankDetailDocuments_InvestorBankDetailId",
                table: "InvestorBankDetailDocuments",
                column: "InvestorBankDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorBankDetails_BankAccountTypeId",
                table: "InvestorBankDetails",
                column: "BankAccountTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorBankDetails_BankId",
                table: "InvestorBankDetails",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorBankDetails_InvestorId_AccountNo",
                table: "InvestorBankDetails",
                columns: new[] { "InvestorId", "AccountNo" });

            migrationBuilder.CreateIndex(
                name: "IX_InvestorChangeLogs_InvestorId",
                table: "InvestorChangeLogs",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorDocuments_DocumentTypeId",
                table: "InvestorDocuments",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorDocuments_InvestorId_DocumentTypeId",
                table: "InvestorDocuments",
                columns: new[] { "InvestorId", "DocumentTypeId" });

            migrationBuilder.CreateIndex(
                name: "IX_InvestorDocuments_PortfolioTypeId",
                table: "InvestorDocuments",
                column: "PortfolioTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorForeignTaxes_CountryId",
                table: "InvestorForeignTaxes",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorForeignTaxes_InvestorId",
                table: "InvestorForeignTaxes",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorHistories_InvestorId",
                table: "InvestorHistories",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorHistories_ProvinceId",
                table: "InvestorHistories",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorLinks_InvestorId",
                table: "InvestorLinks",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorLinks_LinkedInvestorId",
                table: "InvestorLinks",
                column: "LinkedInvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorOriginalLogs_InvestorId",
                table: "InvestorOriginalLogs",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorOriginalLogs_ProvinceId",
                table: "InvestorOriginalLogs",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Investors_CountryId",
                table: "Investors",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Investors_EmailAddress",
                table: "Investors",
                column: "EmailAddress");

            migrationBuilder.CreateIndex(
                name: "IX_Investors_IDNumber",
                table: "Investors",
                column: "IDNumber",
                unique: true,
                filter: "[IDNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Investors_InvestorSourceId",
                table: "Investors",
                column: "InvestorSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Investors_InvestorStatusId",
                table: "Investors",
                column: "InvestorStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Investors_InvestorTypeId",
                table: "Investors",
                column: "InvestorTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Investors_PassportNo",
                table: "Investors",
                column: "PassportNo");

            migrationBuilder.CreateIndex(
                name: "IX_Investors_ProvinceId",
                table: "Investors",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorStatusHistories_InvestorId",
                table: "InvestorStatusHistories",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorStatusHistories_InvestorStatusId",
                table: "InvestorStatusHistories",
                column: "InvestorStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PoliticalSensitivities_InvestorId",
                table: "PoliticalSensitivities",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_Portfolios_InvestorId_PortfolioTypeId",
                table: "Portfolios",
                columns: new[] { "InvestorId", "PortfolioTypeId" });

            migrationBuilder.CreateIndex(
                name: "IX_Portfolios_PortfolioTypeId",
                table: "Portfolios",
                column: "PortfolioTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserComments_CallTypeId",
                table: "UserComments",
                column: "CallTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserComments_InvestorId",
                table: "UserComments",
                column: "InvestorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InvestorBankDetailDocuments");

            migrationBuilder.DropTable(
                name: "InvestorChangeLogs");

            migrationBuilder.DropTable(
                name: "InvestorDocuments");

            migrationBuilder.DropTable(
                name: "InvestorForeignTaxes");

            migrationBuilder.DropTable(
                name: "InvestorHistories");

            migrationBuilder.DropTable(
                name: "InvestorLinks");

            migrationBuilder.DropTable(
                name: "InvestorOriginalLogs");

            migrationBuilder.DropTable(
                name: "InvestorStatusHistories");

            migrationBuilder.DropTable(
                name: "PoliticalSensitivities");

            migrationBuilder.DropTable(
                name: "Portfolios");

            migrationBuilder.DropTable(
                name: "UserComments");

            migrationBuilder.DropTable(
                name: "InvestorBankDetails");

            migrationBuilder.DropTable(
                name: "CallType");

            migrationBuilder.DropTable(
                name: "Investors");
        }
    }
}
