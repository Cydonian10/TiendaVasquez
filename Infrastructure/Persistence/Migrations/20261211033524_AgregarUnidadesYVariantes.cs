using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaVasquez.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarUnidadesYVariantes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "producto_unidades_medida",
                columns: table => new
                {
                    ProductoId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnidadMedidaId = table.Column<Guid>(type: "uuid", nullable: false),
                    FactorConversion = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    EsPrincipal = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_producto_unidades_medida", x => new { x.ProductoId, x.UnidadMedidaId });
                    table.CheckConstraint("ck_producto_unidad_factor_positivo", "\"FactorConversion\" > 0");
                    table.CheckConstraint("ck_producto_unidad_principal_factor", "NOT \"EsPrincipal\" OR \"FactorConversion\" = 1");
                    table.ForeignKey(
                        name: "FK_producto_unidades_medida_productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_producto_unidades_medida_unidades_medida_UnidadMedidaId",
                        column: x => x.UnidadMedidaId,
                        principalTable: "unidades_medida",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "variantes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Sku = table.Column<string>(type: "text", nullable: false),
                    Precio = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Stock = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    ImagenUrl = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_variantes", x => x.Id);
                    table.CheckConstraint("ck_variante_precio_no_negativo", "\"Precio\" >= 0");
                    table.CheckConstraint("ck_variante_stock_no_negativo", "\"Stock\" >= 0");
                    table.ForeignKey(
                        name: "FK_variantes_productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_producto_unidades_medida_ProductoId",
                table: "producto_unidades_medida",
                column: "ProductoId",
                unique: true,
                filter: "\"EsPrincipal\"");

            migrationBuilder.CreateIndex(
                name: "IX_producto_unidades_medida_UnidadMedidaId",
                table: "producto_unidades_medida",
                column: "UnidadMedidaId");

            migrationBuilder.CreateIndex(
                name: "IX_variantes_ProductoId",
                table: "variantes",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_variantes_Sku",
                table: "variantes",
                column: "Sku",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "producto_unidades_medida");

            migrationBuilder.DropTable(
                name: "variantes");
        }
    }
}
