using Lidemia.DataAccess.Entities;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lidemia.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261130062204_m10 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "average_rating",
            table: "supplier_stats");

        migrationBuilder.DropColumn(
            name: "total_orders",
            table: "supplier_stats");

        migrationBuilder.DropColumn(
            name: "total_products",
            table: "supplier_stats");

        migrationBuilder.AddColumn<SupplierStatsDbPayload>(
            name: "stats",
            table: "supplier_stats",
            type: "jsonb",
            nullable: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "stats",
            table: "supplier_stats");

        migrationBuilder.AddColumn<double>(
            name: "average_rating",
            table: "supplier_stats",
            type: "double precision",
            nullable: false,
            defaultValue: 0.0);

        migrationBuilder.AddColumn<int>(
            name: "total_orders",
            table: "supplier_stats",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "total_products",
            table: "supplier_stats",
            type: "integer",
            nullable: false,
            defaultValue: 0);
    }
}
