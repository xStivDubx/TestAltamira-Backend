using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestAltamira.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_trx_ticket_estado",
                table: "trx_ticket",
                sql: "estado IN ('ABIERTO', 'EN_PROGRESO', 'RESUELTO', 'CERRADO')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_trx_ticket_prioridad",
                table: "trx_ticket",
                sql: "prioridad IN ('BAJA', 'MEDIA', 'ALTA', 'CRITICA')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_trx_ticket_tipo",
                table: "trx_ticket",
                sql: "tipo IN ('INCIDENTE', 'SOLICITUD')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_cat_usuario_rol",
                table: "cat_usuario",
                sql: "rol IN ('USUARIO', 'TECNICO')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_trx_ticket_estado",
                table: "trx_ticket");

            migrationBuilder.DropCheckConstraint(
                name: "CK_trx_ticket_prioridad",
                table: "trx_ticket");

            migrationBuilder.DropCheckConstraint(
                name: "CK_trx_ticket_tipo",
                table: "trx_ticket");

            migrationBuilder.DropCheckConstraint(
                name: "CK_cat_usuario_rol",
                table: "cat_usuario");
        }
    }
}
