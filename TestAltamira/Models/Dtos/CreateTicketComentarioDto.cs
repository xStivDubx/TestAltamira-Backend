using System.ComponentModel.DataAnnotations;

namespace TestAltamira.Models.Dtos
{
    public class CreateTicketComentarioDto
    {

        [Required(ErrorMessage = "El idticket es obligatorio.")]
        public int IdTicket { get; set; }

        [Required(ErrorMessage = "El idUsuario es obligatorio.")]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        public string Comentario { get; set; } = string.Empty;



    }
}
