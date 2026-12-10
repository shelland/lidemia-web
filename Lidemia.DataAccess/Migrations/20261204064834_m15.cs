using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lidemia.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261204064834_m15 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "price",
            table: "products",
            type: "numeric",
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "numeric");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "price",
            table: "products",
            type: "numeric",
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "numeric",
            oldNullable: true);
    }
}
