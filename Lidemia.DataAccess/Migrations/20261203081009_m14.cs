using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Lidemia.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261203081009_m14 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "supplier_blogs",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                supplier_id = table.Column<long>(type: "bigint", nullable: false),
                title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                content = table.Column<string>(type: "text", nullable: true),
                status = table.Column<int>(type: "integer", nullable: false),
                cover_url = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                row_version = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                create_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                update_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_supplier_blogs", x => x.id);
                table.ForeignKey(
                    name: "fk_supplier_blogs_suppliers_supplier_id",
                    column: x => x.supplier_id,
                    principalTable: "suppliers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_supplier_blogs_is_active",
            table: "supplier_blogs",
            column: "is_active");

        migrationBuilder.CreateIndex(
            name: "ix_supplier_blogs_supplier_id_is_active",
            table: "supplier_blogs",
            columns: new[] { "supplier_id", "is_active" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "supplier_blogs");
    }
}
