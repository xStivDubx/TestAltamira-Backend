using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestAltamira.Models.Dtos
{
    public class TicketComentarioDto
    {

        public int IdComentario { get; set; }

        public int IdTicket { get; set; }

        public int IdUsuario { get; set; }

        
        public string Comentario { get; set; } = string.Empty;


        public DateTime FechaCreado { get; set; } = DateTime.Now;


    }
}
