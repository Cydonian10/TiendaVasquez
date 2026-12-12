using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaVasquez.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DescuentosPorProductoYPrecioCompra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PrecioCompra",
                table: "variantes",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoDescuento",
                table: "productos",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UmbralDescuento",
                table: "productos",
                type: "numeric(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE productos AS p
                SET "UmbralDescuento" = c."Umbral", "MontoDescuento" = c."Monto"
                FROM venta_configuracion_descuento AS c
                WHERE c."Id" = 1 AND c."Umbral" IS NOT NULL AND c."Monto" IS NOT NULL;
                """);

            migrationBuilder.DropTable(
                name: "venta_configuracion_descuento");

            migrationBuilder.AddCheckConstraint(
                name: "ck_variante_precio_compra_no_negativo",
                table: "variantes",
                sql: "\"PrecioCompra\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_producto_descuento",
                table: "productos",
                sql: "(\"UmbralDescuento\" IS NULL AND \"MontoDescuento\" IS NULL)\n    OR (\"UmbralDescuento\" IS NOT NULL AND \"MontoDescuento\" IS NOT NULL\n        AND \"UmbralDescuento\" > 0 AND \"MontoDescuento\" > 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_variante_precio_compra_no_negativo",
                table: "variantes");

            migrationBuilder.DropCheckConstraint(
                name: "ck_producto_descuento",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "PrecioCompra",
                table: "variantes");

            migrationBuilder.DropColumn(
                name: "MontoDescuento",
                table: "productos");

            migrationBuilder.DropColumn(
                name: "UmbralDescuento",
                table: "productos");

            migrationBuilder.CreateTable(
                name: "venta_configuracion_descuento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    Umbral = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_venta_configuracion_descuento", x => x.Id);
                    table.CheckConstraint("ck_configuracion_descuento", "\"Id\" = 1 AND ((\"Umbral\" IS NULL AND \"Monto\" IS NULL)\n    OR (\"Umbral\" IS NOT NULL AND \"Monto\" IS NOT NULL AND \"Umbral\" > 0 AND \"Monto\" > 0))");
                });

            migrationBuilder.InsertData(
                table: "venta_configuracion_descuento",
                columns: new[] { "Id", "Monto", "Umbral" },
                values: new object[] { 1, null, null });
        }
    }
}
