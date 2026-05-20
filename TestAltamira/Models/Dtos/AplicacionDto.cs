using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestAltamira.Models.Dtos
{
    public class AplicacionDto
    {

        public int IdAplicacion { get; set; }

        public string Nombre { get; set; } = string.Empty;


        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaCreado { get; set; } = DateTime.Now;

        public DateTime? FechaActualizado { get; set; }
    }
}
