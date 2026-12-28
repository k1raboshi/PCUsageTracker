using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PCUsageTracker.Data.Migrations;

/// <inheritdoc />
public partial class _20261227104749_AddExePathAndDisplayName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "DisplayName",
            table: "Apps",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ExePath",
            table: "Apps",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DisplayName",
            table: "Apps");

        migrationBuilder.DropColumn(
            name: "ExePath",
            table: "Apps");
    }
}
