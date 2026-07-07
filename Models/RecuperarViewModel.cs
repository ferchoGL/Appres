using System.ComponentModel.DataAnnotations;

namespace Appres.Models
{
    public class RecuperarViewModel
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [EmailAddress(ErrorMessage = "El correo electrónico debe de ser válido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public string CodigoReset { get; set; }
    }
}
