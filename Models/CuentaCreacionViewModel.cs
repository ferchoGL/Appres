using Microsoft.AspNetCore.Mvc.Rendering;

namespace Appres.Models
{
    public class CuentaCreacionViewModel : CuentaModel
    {
        public IEnumerable<SelectListItem> TiposCuentas { get; set; }
    }
}
