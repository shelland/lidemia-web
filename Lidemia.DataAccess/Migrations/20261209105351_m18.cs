using Lidemia.DataAccess.Entities.Misc;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lidemia.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261209105351_m18 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "supplier_addresses",
            table: "products");

        migrationBuilder.DropColumn(name: "delivery_types", table: "products");
        migrationBuilder.AddColumn<ProductDeliveryDbModel>(name: "delivery_types", table: "products", type: "jsonb", nullable: false, defaultValueSql: "'{}'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "delivery_types", table: "products");

        migrationBuilder.AddColumn<long[]>(name: "delivery_types", table: "products", type: "bigint[]", nullable: false, defaultValueSql: "'{}'");

        migrationBuilder.AddColumn<long[]>(
            name: "supplier_addresses",
            table: "products",
            type: "bigint[]",
            nullable: true);
    }
}
