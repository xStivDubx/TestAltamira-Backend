using System.ComponentModel.DataAnnotations;

namespace TestAltamira.Models.Dtos
{
    public class CreateTicketDto
    {

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El maximo de caracteres son 150")]
        [MinLength(3, ErrorMessage = "El minimo de caracteres son 3")]
        public string Titulo { get; set; } = string.Empty;


        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El Tipo es obligatorio.")]
        [MaxLength(20, ErrorMessage = "El maximo de caracteres son 20")]
        [MinLength(3, ErrorMessage = "El minimo de caracteres son 3")]
        public string Tipo { get; set; } = string.Empty;


        [Required(ErrorMessage = "La Prioridad es obligatoria.")]
        [MaxLength(20, ErrorMessage = "El maximo de caracteres son 20")]
        [MinLength(3, ErrorMessage = "El minimo de caracteres son 3")]
        public string Prioridad { get; set; } = string.Empty;


        public string Estado { get; set; } = string.Empty;


        [Required(ErrorMessage = "La Aplicacion es obligatoria.")]
        public int IdAplicacion { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        public int IdUsuarioCreador { get; set; }


        public int? IdUsuarioAsignado { get; set; }


   

    }
}
