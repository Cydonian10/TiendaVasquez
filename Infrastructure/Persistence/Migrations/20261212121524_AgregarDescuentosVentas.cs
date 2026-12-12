using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaVasquez.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDescuentosVentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Descuento",
                table: "venta_detalles",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TipoDescuento",
                table: "venta_detalles",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "venta_configuracion_descuento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Umbral = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true)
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

            migrationBuilder.AddCheckConstraint(
                name: "ck_detalle_venta_descuento",
                table: "venta_detalles",
                sql: "\"Descuento\" >= 0 AND \"Descuento\" <= \"Subtotal\"\n    AND ((\"TipoDescuento\" = 0 AND \"Descuento\" = 0) OR \"TipoDescuento\" = 1\n        OR (\"TipoDescuento\" = 2 AND \"Descuento\" > 0))");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "venta_configuracion_descuento");

            migrationBuilder.DropCheckConstraint(
                name: "ck_detalle_venta_descuento",
                table: "venta_detalles");

            migrationBuilder.DropColumn(
                name: "Descuento",
                table: "venta_detalles");

            migrationBuilder.DropColumn(
                name: "TipoDescuento",
                table: "venta_detalles");
        }
    }
}
