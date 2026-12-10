using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lidemia.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261207110411_m16 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_wish_list_items_product_id",
            table: "wish_list_items");

        migrationBuilder.CreateIndex(
            name: "ix_wish_list_items_product_id_customer_id",
            table: "wish_list_items",
            columns: new[] { "product_id", "customer_id" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_wish_list_items_product_id_customer_id",
            table: "wish_list_items");

        migrationBuilder.CreateIndex(
            name: "ix_wish_list_items_product_id",
            table: "wish_list_items",
            column: "product_id");
    }
}
