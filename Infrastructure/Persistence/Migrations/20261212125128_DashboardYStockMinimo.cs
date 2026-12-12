using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaVasquez.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DashboardYStockMinimo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CostoUnitarioPrincipal",
                table: "venta_detalles",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductoId",
                table: "venta_detalles",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "StockMinimo",
                table: "productos",
                type: "numeric(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_producto_stock_minimo",
                table: "productos",
                sql: "\"StockMinimo\" >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_producto_stock_minimo",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "CostoUnitarioPrincipal",
                table: "venta_detalles");

            migrationBuilder.DropColumn(
                name: "ProductoId",
                table: "venta_detalles");

            migrationBuilder.DropColumn(
                name: "StockMinimo",
                table: "productos");
        }
    }
}
