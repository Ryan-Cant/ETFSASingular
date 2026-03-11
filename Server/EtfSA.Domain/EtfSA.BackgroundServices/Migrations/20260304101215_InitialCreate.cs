using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EtfSA.BackgroundServices.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ServerProgramLogs",
                columns: table => new
                {
                    ServerProgramLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServerProgramId = table.Column<int>(type: "int", nullable: false),
                    LogMessage = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    LogDateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServerProgramLogs", x => x.ServerProgramLogId);
                });

            migrationBuilder.CreateTable(
                name: "ServerPrograms",
                columns: table => new
                {
                    ServerProgramId = table.Column<int>(type: "int", nullable: false),
                    ServerProgramName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Info = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ActiveInd = table.Column<bool>(type: "bit", nullable: false),
                    IntervalMs = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServerPrograms", x => x.ServerProgramId);
                });

            migrationBuilder.CreateTable(
                name: "ServerProgramJobs",
                columns: table => new
                {
                    ServerProgramJobId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServerProgramId = table.Column<int>(type: "int", nullable: false),
                    JobName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastRunDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConcurrencyStamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServerProgramJobs", x => x.ServerProgramJobId);
                    table.ForeignKey(
                        name: "FK_ServerProgramJobs_ServerPrograms_ServerProgramId",
                        column: x => x.ServerProgramId,
                        principalTable: "ServerPrograms",
                        principalColumn: "ServerProgramId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServerProgramJobs_ServerProgramId_JobName",
                table: "ServerProgramJobs",
                columns: new[] { "ServerProgramId", "JobName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServerProgramLogs_LogDateTime",
                table: "ServerProgramLogs",
                column: "LogDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_ServerProgramLogs_ServerProgramId",
                table: "ServerProgramLogs",
                column: "ServerProgramId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServerProgramJobs");

            migrationBuilder.DropTable(
                name: "ServerProgramLogs");

            migrationBuilder.DropTable(
                name: "ServerPrograms");
        }
    }
}
