using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PCUsageTracker.Data.Migrations;

/// <inheritdoc />
public partial class _20261227092416_AddCategory : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Category",
            table: "Apps",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Category",
            table: "Apps");
    }
}
