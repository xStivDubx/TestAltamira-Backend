using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestAltamira.Migrations
{
    /// <inheritdoc />
    public partial class CambioCamposFecha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "creado_en",
                table: "trx_ticket_historial",
                newName: "fecha_creado");

            migrationBuilder.RenameColumn(
                name: "creado_en",
                table: "trx_ticket_comentario",
                newName: "fecha_creado");

            migrationBuilder.RenameColumn(
                name: "resuelto_en",
                table: "trx_ticket",
                newName: "fecha_resuelto");

            migrationBuilder.RenameColumn(
                name: "creado_en",
                table: "trx_ticket",
                newName: "fecha_creado");

            migrationBuilder.RenameColumn(
                name: "cerrado_en",
                table: "trx_ticket",
                newName: "fecha_cerrado");

            migrationBuilder.RenameColumn(
                name: "actualizado_en",
                table: "trx_ticket",
                newName: "fecha_actualizado");

            migrationBuilder.RenameColumn(
                name: "creado_en",
                table: "cat_usuario",
                newName: "fecha_creado");

            migrationBuilder.RenameColumn(
                name: "actualizado_en",
                table: "cat_usuario",
                newName: "fecha_actualizado");

            migrationBuilder.RenameColumn(
                name: "creado_en",
                table: "cat_aplicacion",
                newName: "fecha_creado");

            migrationBuilder.RenameColumn(
                name: "actualizado_en",
                table: "cat_aplicacion",
                newName: "fecha_actualizado");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "fecha_creado",
                table: "trx_ticket_historial",
                newName: "creado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_creado",
                table: "trx_ticket_comentario",
                newName: "creado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_resuelto",
                table: "trx_ticket",
                newName: "resuelto_en");

            migrationBuilder.RenameColumn(
                name: "fecha_creado",
                table: "trx_ticket",
                newName: "creado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_cerrado",
                table: "trx_ticket",
                newName: "cerrado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_actualizado",
                table: "trx_ticket",
                newName: "actualizado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_creado",
                table: "cat_usuario",
                newName: "creado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_actualizado",
                table: "cat_usuario",
                newName: "actualizado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_creado",
                table: "cat_aplicacion",
                newName: "creado_en");

            migrationBuilder.RenameColumn(
                name: "fecha_actualizado",
                table: "cat_aplicacion",
                newName: "actualizado_en");
        }
    }
}
