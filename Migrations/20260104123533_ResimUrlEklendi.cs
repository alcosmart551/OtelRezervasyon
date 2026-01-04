using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtelRezervasyonProject.Migrations
{
    /// <inheritdoc />
    public partial class ResimUrlEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OlusturmaTarihi",
                table: "Rezervasyonlar");

            migrationBuilder.AlterColumn<decimal>(
                name: "ToplamTutar",
                table: "Rezervasyonlar",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "GirisTarihi",
                table: "Rezervasyonlar",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CikisTarihi",
                table: "Rezervasyonlar",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<string>(
                name: "ResimUrl",
                table: "Oteller",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Yildiz",
                table: "Oteller",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ResimUrl",
                table: "Odalar",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResimUrl",
                table: "Oteller");

            migrationBuilder.DropColumn(
                name: "Yildiz",
                table: "Oteller");

            migrationBuilder.DropColumn(
                name: "ResimUrl",
                table: "Odalar");

            migrationBuilder.AlterColumn<decimal>(
                name: "ToplamTutar",
                table: "Rezervasyonlar",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "GirisTarihi",
                table: "Rezervasyonlar",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "CikisTarihi",
                table: "Rezervasyonlar",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<DateTime>(
                name: "OlusturmaTarihi",
                table: "Rezervasyonlar",
                type: "datetime2",
                nullable: true);
        }
    }
}
