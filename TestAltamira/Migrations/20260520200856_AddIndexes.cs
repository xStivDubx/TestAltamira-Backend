using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestAltamira.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_historial_fecha_creado",
                table: "trx_ticket_historial",
                column: "fecha_creado");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_comentario_fecha_creado",
                table: "trx_ticket_comentario",
                column: "fecha_creado");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_estado",
                table: "trx_ticket",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_fecha_creado",
                table: "trx_ticket",
                column: "fecha_creado");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_prioridad",
                table: "trx_ticket",
                column: "prioridad");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_trx_ticket_historial_fecha_creado",
                table: "trx_ticket_historial");

            migrationBuilder.DropIndex(
                name: "IX_trx_ticket_comentario_fecha_creado",
                table: "trx_ticket_comentario");

            migrationBuilder.DropIndex(
                name: "IX_trx_ticket_estado",
                table: "trx_ticket");

            migrationBuilder.DropIndex(
                name: "IX_trx_ticket_fecha_creado",
                table: "trx_ticket");

            migrationBuilder.DropIndex(
                name: "IX_trx_ticket_prioridad",
                table: "trx_ticket");
        }
    }
}
