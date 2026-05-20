using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestAltamira.Models
{
    [Table("trx_ticket_comentario")]
    public class TicketComentario
    {
        [Key]
        [Column("id_comentario")]
        public int IdComentario { get; set; }

        [Column("id_ticket")]
        public int IdTicket { get; set; }

        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("comentario")]
        public string Comentario { get; set; } = string.Empty;

        [Column("fecha_creado")]
        public DateTime FechaCreado { get; set; } = DateTime.Now;

        // Relaciones
        [ForeignKey(nameof(IdTicket))]
        public Ticket? Ticket { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }
    }
}
