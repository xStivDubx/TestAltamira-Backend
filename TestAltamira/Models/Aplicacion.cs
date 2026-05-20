using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace TestAltamira.Models
{
    [Table("cat_aplicacion")]
    public class Aplicacion
    {
        [Key]
        [Column("id_aplicacion")]
        public int IdAplicacion { get; set; }

        [Column("nombre")]
        [MaxLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Column("descripcion")]
        [MaxLength(500)]
        public string? Descripcion { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;

        [Column("fecha_creado")]
        public DateTime FechaCreado { get; set; } = DateTime.Now;

        [Column("fecha_actualizado")]
        public DateTime? FechaActualizado { get; set; }

      
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
