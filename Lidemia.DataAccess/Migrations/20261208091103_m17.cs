using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Lidemia.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261208091103_m17 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "row_version",
            table: "password_resets",
            type: "integer",
            nullable: false,
            defaultValue: 1,
            oldClrType: typeof(int),
            oldType: "integer");

        migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "create_date",
            table: "password_resets",
            type: "timestamp with time zone",
            nullable: false,
            defaultValueSql: "now()",
            oldClrType: typeof(DateTimeOffset),
            oldType: "timestamp with time zone");

        migrationBuilder.AlterColumn<long>(
            name: "id",
            table: "password_resets",
            type: "bigint",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint")
            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn)
            .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

        migrationBuilder.CreateIndex(
            name: "ix_promo_codes_code",
            table: "promo_codes",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_password_resets_is_active",
            table: "password_resets",
            column: "is_active");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_promo_codes_code",
            table: "promo_codes");

        migrationBuilder.DropIndex(
            name: "ix_password_resets_is_active",
            table: "password_resets");

        migrationBuilder.AlterColumn<int>(
            name: "row_version",
            table: "password_resets",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldDefaultValue: 1);

        migrationBuilder.AlterColumn<DateTimeOffset>(
            name: "create_date",
            table: "password_resets",
            type: "timestamp with time zone",
            nullable: false,
            oldClrType: typeof(DateTimeOffset),
            oldType: "timestamp with time zone",
            oldDefaultValueSql: "now()");

        migrationBuilder.AlterColumn<long>(
            name: "id",
            table: "password_resets",
            type: "bigint",
            nullable: false,
            oldClrType: typeof(long),
            oldType: "bigint")
            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn)
            .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn);
    }
}
