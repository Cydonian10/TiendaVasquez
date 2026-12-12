using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TiendaVasquez.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarVentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ventas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Numero = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    FechaUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioId = table.Column<string>(type: "text", nullable: false),
                    Vendedor = table.Column<string>(type: "text", nullable: false),
                    MedioPago = table.Column<int>(type: "integer", nullable: false),
                    Total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    EfectivoRecibido = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    Vuelto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ventas", x => x.Id);
                    table.CheckConstraint("ck_venta_pago", "(\"MedioPago\" = 1 AND \"EfectivoRecibido\" IS NOT NULL AND \"Vuelto\" IS NOT NULL\n    AND \"EfectivoRecibido\" >= \"Total\" AND \"Vuelto\" = \"EfectivoRecibido\" - \"Total\")\nOR (\"MedioPago\" IN (2, 3) AND \"EfectivoRecibido\" IS NULL AND \"Vuelto\" IS NULL)");
                    table.CheckConstraint("ck_venta_total", "\"Total\" >= 0");
                });

            migrationBuilder.CreateTable(
                name: "venta_detalles",
                columns: table => new
                {
                    VentaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Linea = table.Column<int>(type: "integer", nullable: false),
                    VarianteId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnidadMedidaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Producto = table.Column<string>(type: "text", nullable: false),
                    Variante = table.Column<string>(type: "text", nullable: false),
                    Sku = table.Column<string>(type: "text", nullable: false),
                    Unidad = table.Column<string>(type: "text", nullable: false),
                    Factor = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Cantidad = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    CantidadPrincipal = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Subtotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_venta_detalles", x => new { x.VentaId, x.Linea });
                    table.CheckConstraint("ck_detalle_venta_cantidades", "\"Cantidad\" > 0 AND \"Factor\" > 0 AND \"CantidadPrincipal\" = \"Cantidad\" * \"Factor\"");
                    table.CheckConstraint("ck_detalle_venta_importes", "\"PrecioUnitario\" >= 0 AND \"Subtotal\" = round(\"Cantidad\" * \"PrecioUnitario\", 2)");
                    table.ForeignKey(
                        name: "FK_venta_detalles_ventas_VentaId",
                        column: x => x.VentaId,
                        principalTable: "ventas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ventas_FechaUtc_Numero",
                table: "ventas",
                columns: new[] { "FechaUtc", "Numero" });

            migrationBuilder.CreateIndex(
                name: "IX_ventas_Numero",
                table: "ventas",
                column: "Numero",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "venta_detalles");

            migrationBuilder.DropTable(
                name: "ventas");
        }
    }
}
