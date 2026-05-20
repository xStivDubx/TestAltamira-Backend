using System.ComponentModel.DataAnnotations;

namespace TestAltamira.Models.Dtos
{
    public class CreateAplicacionDto
    {

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(150, ErrorMessage ="El maximo de caracteres son 150")]
        [MinLength(3, ErrorMessage = "El minimo de caracteres son 3")]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "El maximo de caracteres son 500")]
        public string? Descripcion { get; set; }


    }
}
