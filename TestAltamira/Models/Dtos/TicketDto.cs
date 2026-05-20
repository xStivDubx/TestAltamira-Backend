using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestAltamira.Models.Dtos
{
    public class TicketDto
    {

        public int IdTicket { get; set; }

        public string Titulo { get; set; } = string.Empty;

 
        public string Descripcion { get; set; } = string.Empty;


        public string Tipo { get; set; } = string.Empty;

        public string Prioridad { get; set; } = string.Empty;


        public string Estado { get; set; } = string.Empty;


        public int IdAplicacion { get; set; }


        public int IdUsuarioCreador { get; set; }


        public int? IdUsuarioAsignado { get; set; }


        public DateTime FechaCreado { get; set; } = DateTime.Now;


        public DateTime? FechaActualizado { get; set; }


        public DateTime? FechaResuelto { get; set; }


        public DateTime? FechaCerrado { get; set; }

    }
}
