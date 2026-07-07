using System.ComponentModel.DataAnnotations;

namespace Appres.Models
{
    public class CategoriaModel
    {
        public int Id { get; set; }
        [Required]
        [StringLength(maximumLength:50, ErrorMessage = "El nombre no puede exceder los {1} caracteres.")]
        public string Nombre { get; set; }
        [Display(Name = "Tipo de Operación")]
        public TipoOperacionModel TipoTransaccionId { get; set; }
        public int UsuarioId { get; set; }
    }
}
