using System.ComponentModel.DataAnnotations;

namespace Appres.Models
{
    public class RecuperarPasswordViewModel
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [EmailAddress(ErrorMessage ="El correo electrónico debe de ser válido")]
        public string Email { get; set; }
    }
}
