using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace TestAltamira.Models
{
    [Table("cat_usuario")]
    public class Usuario
    {
        [Key]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Column("nombre")]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Column("correo")]
        [MaxLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Column("password_hash")]
        [MaxLength(500)]
        public string PasswordHash { get; set; } = string.Empty;

        [Column("rol")]
        [MaxLength(50)]
        public string Rol { get; set; } = string.Empty;

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Column("fecha_creado")]
        public DateTime FechaCreado { get; set; } = DateTime.Now;

        [Column("fecha_actualizado")]
        public DateTime? FechaActualizado { get; set; }

        // Relaciones
        public ICollection<Ticket>? TicketsCreados { get; set; }

        public ICollection<Ticket>? TicketsAsignados { get; set; }

        public ICollection<TicketComentario>? Comentarios { get; set; }
    }
}
