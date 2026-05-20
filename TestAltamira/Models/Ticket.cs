using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestAltamira.Models
{
    [Table("trx_ticket")]
    public class Ticket
    {

        [Key]
        [Column("id_ticket")]
        public int IdTicket { get; set; }

        [Column("titulo")]
        [MaxLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Column("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("tipo")]
        [MaxLength(20)]
        public string Tipo { get; set; } = string.Empty;

        [Column("prioridad")]
        [MaxLength(20)]
        public string Prioridad { get; set; } = string.Empty;

        [Column("estado")]
        [MaxLength(20)]
        public string Estado { get; set; } = string.Empty;

        [Column("id_aplicacion")]
        public int IdAplicacion { get; set; }

        [Column("id_usuario_creador")]
        public int IdUsuarioCreador { get; set; }

        [Column("id_usuario_asignado")]
        public int? IdUsuarioAsignado { get; set; }

        [Column("fecha_creado")]
        public DateTime FechaCreado { get; set; } = DateTime.Now;

        [Column("fecha_actualizado")]
        public DateTime? FechaActualizado { get; set; }

        [Column("fecha_resuelto")]
        public DateTime? FechaResuelto { get; set; }

        [Column("fecha_cerrado")]
        public DateTime? FechaCerrado { get; set; }

        // Relaciones
        [ForeignKey(nameof(IdAplicacion))]
        public Aplicacion? Aplicacion { get; set; }

        [ForeignKey(nameof(IdUsuarioCreador))]
        public Usuario? UsuarioCreador { get; set; }

        [ForeignKey(nameof(IdUsuarioAsignado))]
        public Usuario? UsuarioAsignado { get; set; }

        public ICollection<TicketComentario>? Comentarios { get; set; }

        public ICollection<TicketHistorial>? HistorialEstados { get; set; }
    }
}
