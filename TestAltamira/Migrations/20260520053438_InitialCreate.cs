using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestAltamira.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cat_aplicacion",
                columns: table => new
                {
                    id_aplicacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    activo = table.Column<bool>(type: "bit", nullable: false),
                    creado_en = table.Column<DateTime>(type: "datetime2", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cat_aplicacion", x => x.id_aplicacion);
                });

            migrationBuilder.CreateTable(
                name: "cat_usuario",
                columns: table => new
                {
                    id_usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    password_hash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    rol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    activo = table.Column<bool>(type: "bit", nullable: false),
                    creado_en = table.Column<DateTime>(type: "datetime2", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cat_usuario", x => x.id_usuario);
                });

            migrationBuilder.CreateTable(
                name: "trx_ticket",
                columns: table => new
                {
                    id_ticket = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    prioridad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    id_aplicacion = table.Column<int>(type: "int", nullable: false),
                    id_usuario_creador = table.Column<int>(type: "int", nullable: false),
                    id_usuario_asignado = table.Column<int>(type: "int", nullable: true),
                    creado_en = table.Column<DateTime>(type: "datetime2", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "datetime2", nullable: true),
                    resuelto_en = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cerrado_en = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trx_ticket", x => x.id_ticket);
                    table.ForeignKey(
                        name: "FK_trx_ticket_cat_aplicacion_id_aplicacion",
                        column: x => x.id_aplicacion,
                        principalTable: "cat_aplicacion",
                        principalColumn: "id_aplicacion",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_trx_ticket_cat_usuario_id_usuario_asignado",
                        column: x => x.id_usuario_asignado,
                        principalTable: "cat_usuario",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_trx_ticket_cat_usuario_id_usuario_creador",
                        column: x => x.id_usuario_creador,
                        principalTable: "cat_usuario",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "trx_ticket_comentario",
                columns: table => new
                {
                    id_comentario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_ticket = table.Column<int>(type: "int", nullable: false),
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    comentario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    creado_en = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trx_ticket_comentario", x => x.id_comentario);
                    table.ForeignKey(
                        name: "FK_trx_ticket_comentario_cat_usuario_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "cat_usuario",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_trx_ticket_comentario_trx_ticket_id_ticket",
                        column: x => x.id_ticket,
                        principalTable: "trx_ticket",
                        principalColumn: "id_ticket",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trx_ticket_historial",
                columns: table => new
                {
                    id_historial = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_ticket = table.Column<int>(type: "int", nullable: false),
                    estado_anterior = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    estado_nuevo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    id_usuario_cambio = table.Column<int>(type: "int", nullable: false),
                    comentario = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    creado_en = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trx_ticket_historial", x => x.id_historial);
                    table.ForeignKey(
                        name: "FK_trx_ticket_historial_cat_usuario_id_usuario_cambio",
                        column: x => x.id_usuario_cambio,
                        principalTable: "cat_usuario",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_trx_ticket_historial_trx_ticket_id_ticket",
                        column: x => x.id_ticket,
                        principalTable: "trx_ticket",
                        principalColumn: "id_ticket",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_id_aplicacion",
                table: "trx_ticket",
                column: "id_aplicacion");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_id_usuario_asignado",
                table: "trx_ticket",
                column: "id_usuario_asignado");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_id_usuario_creador",
                table: "trx_ticket",
                column: "id_usuario_creador");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_comentario_id_ticket",
                table: "trx_ticket_comentario",
                column: "id_ticket");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_comentario_id_usuario",
                table: "trx_ticket_comentario",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_historial_id_ticket",
                table: "trx_ticket_historial",
                column: "id_ticket");

            migrationBuilder.CreateIndex(
                name: "IX_trx_ticket_historial_id_usuario_cambio",
                table: "trx_ticket_historial",
                column: "id_usuario_cambio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "trx_ticket_comentario");

            migrationBuilder.DropTable(
                name: "trx_ticket_historial");

            migrationBuilder.DropTable(
                name: "trx_ticket");

            migrationBuilder.DropTable(
                name: "cat_aplicacion");

            migrationBuilder.DropTable(
                name: "cat_usuario");
        }
    }
}
