using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PCUsageTracker.Data.Migrations;

/// <inheritdoc />
public partial class _20261223123755_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Apps",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProcessName = table.Column<string>(type: "TEXT", nullable: false),
                ColorIndex = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Apps", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UsageSpans",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AppId = table.Column<int>(type: "INTEGER", nullable: false),
                Title = table.Column<string>(type: "TEXT", nullable: false),
                StartUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                EndUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UsageSpans", x => x.Id);
                table.ForeignKey(
                    name: "FK_UsageSpans_Apps_AppId",
                    column: x => x.AppId,
                    principalTable: "Apps",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Apps_ProcessName",
            table: "Apps",
            column: "ProcessName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UsageSpans_AppId",
            table: "UsageSpans",
            column: "AppId");

        migrationBuilder.CreateIndex(
            name: "IX_UsageSpans_StartUtc",
            table: "UsageSpans",
            column: "StartUtc");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "UsageSpans");

        migrationBuilder.DropTable(
            name: "Apps");
    }
}
