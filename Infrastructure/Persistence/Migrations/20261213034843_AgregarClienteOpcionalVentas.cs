using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaVasquez.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarClienteOpcionalVentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ClienteId",
                table: "ventas",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClienteNombre",
                table: "ventas",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ventas_ClienteId",
                table: "ventas",
                column: "ClienteId");

            migrationBuilder.AddForeignKey(
                name: "FK_ventas_AspNetUsers_ClienteId",
                table: "ventas",
                column: "ClienteId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ventas_AspNetUsers_ClienteId",
                table: "ventas");

            migrationBuilder.DropIndex(
                name: "IX_ventas_ClienteId",
                table: "ventas");

            migrationBuilder.DropColumn(
                name: "ClienteId",
                table: "ventas");

            migrationBuilder.DropColumn(
                name: "ClienteNombre",
                table: "ventas");
        }
    }
}
