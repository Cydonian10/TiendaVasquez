using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaVasquez.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAtributosVariantes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_variantes_ProductoId",
                table: "variantes");

            migrationBuilder.AddColumn<string>(
                name: "FirmaAtributos",
                table: "variantes",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "atributos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_atributos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "valores_atributo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AtributoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Valor = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_valores_atributo", x => x.Id);
                    table.UniqueConstraint("AK_valores_atributo_AtributoId_Id", x => new { x.AtributoId, x.Id });
                    table.ForeignKey(
                        name: "FK_valores_atributo_atributos_AtributoId",
                        column: x => x.AtributoId,
                        principalTable: "atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "variante_atributos",
                columns: table => new
                {
                    VarianteId = table.Column<Guid>(type: "uuid", nullable: false),
                    AtributoId = table.Column<Guid>(type: "uuid", nullable: false),
                    ValorAtributoId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_variante_atributos", x => new { x.VarianteId, x.AtributoId });
                    table.ForeignKey(
                        name: "FK_variante_atributos_atributos_AtributoId",
                        column: x => x.AtributoId,
                        principalTable: "atributos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_variante_atributos_valores_atributo_AtributoId_ValorAtribut~",
                        columns: x => new { x.AtributoId, x.ValorAtributoId },
                        principalTable: "valores_atributo",
                        principalColumns: new[] { "AtributoId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_variante_atributos_variantes_VarianteId",
                        column: x => x.VarianteId,
                        principalTable: "variantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_variantes_ProductoId_FirmaAtributos",
                table: "variantes",
                columns: new[] { "ProductoId", "FirmaAtributos" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_variante_atributos_AtributoId_ValorAtributoId",
                table: "variante_atributos",
                columns: new[] { "AtributoId", "ValorAtributoId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "variante_atributos");

            migrationBuilder.DropTable(
                name: "valores_atributo");

            migrationBuilder.DropTable(
                name: "atributos");

            migrationBuilder.DropIndex(
                name: "IX_variantes_ProductoId_FirmaAtributos",
                table: "variantes");

            migrationBuilder.DropColumn(
                name: "FirmaAtributos",
                table: "variantes");

            migrationBuilder.CreateIndex(
                name: "IX_variantes_ProductoId",
                table: "variantes",
                column: "ProductoId");
        }
    }
}
