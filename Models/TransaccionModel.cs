using System.ComponentModel.DataAnnotations;

namespace Appres.Models
{
    public class TransaccionModel
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        [Display(Name = "Fecha de la Transacción")]
        [DataType(DataType.DateTime)]
        public DateTime FechaTransaccion { get; set; } = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd hh:MM tt"));
        public decimal Monto { get; set; }
        [StringLength(maximumLength: 1000, ErrorMessage = "La nota no puede exceder los {1} caracteres.")]
        public string Nota { get; set; }
        [Display(Name = "Cuenta")]
        [Range(1, maximum: int.MaxValue, ErrorMessage = "Debe seleccionar una cuenta.")]
        public int CuentaId { get; set; }
        [Display(Name = "Categoría")]
        [Range(1, maximum: int.MaxValue, ErrorMessage = "Debe seleccionar una categoría.")]
        public int CategoriaId { get; set; }
        [Display(Name = "Tipo de Transacción")]
        public TipoOperacionModel TipoTransaccionId { get; set; } = TipoOperacionModel.Ingreso;
        public string Cuenta { get; set; }
        public string Categoria { get; set; }
    }
}
