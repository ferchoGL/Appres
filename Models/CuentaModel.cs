using Appres.Validations;
using System.ComponentModel.DataAnnotations;

namespace Appres.Models
{
    public class CuentaModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(50)]
        [LetraCapital]
        public string Nombre { get; set; }

        [Display(Name = "Tipo de Cuenta")]
        public int TipoCuentaId { get; set; }

        public decimal Balance { get; set; }

        [StringLength(maximumLength: 1000)]
        public string Descripcion {  get; set; }
        
        public int UsuarioId { get; set; }

        public string TipoCuenta { get; set; }
    }
}
