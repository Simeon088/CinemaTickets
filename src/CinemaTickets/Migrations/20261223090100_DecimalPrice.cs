using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cinemaTickets.Migrations;

public partial class DecimalPrice : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(name: "Price", table: "Movies", type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, oldClrType: typeof(double), oldType: "float");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<double>(name: "Price", table: "Movies", type: "float", nullable: false, oldClrType: typeof(decimal), oldType: "decimal(10,2)", oldPrecision: 10, oldScale: 2);
    }
}
