using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestAltamira.Models
{
    [Table("trx_ticket_historial")]
    public class TicketHistorial
    {
        [Key]
        [Column("id_historial")]
        public int IdHistorial { get; set; }

        [Column("id_ticket")]
        public int IdTicket { get; set; }

        [Column("estado_anterior")]
        [MaxLength(20)]
        public string EstadoAnterior { get; set; } = string.Empty;

        [Column("estado_nuevo")]
        [MaxLength(20)]
        public string EstadoNuevo { get; set; } = string.Empty;

        [Column("id_usuario_cambio")]
        public int IdUsuarioCambio { get; set; }

        [Column("comentario")]
        [MaxLength(500)]
        public string? Comentario { get; set; }

        [Column("fecha_creado")]
        public DateTime FechaCreado { get; set; } = DateTime.Now;

        // Relaciones
        [ForeignKey(nameof(IdTicket))]
        public Ticket? Ticket { get; set; }

        [ForeignKey(nameof(IdUsuarioCambio))]
        public Usuario? UsuarioCambio { get; set; }
    }
}
