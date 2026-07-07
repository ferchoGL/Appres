namespace Appres.Models
{
    public class IndiceCuentasViewModel
    {
        public string TipoCuenta { get; set; }
        public IEnumerable<CuentaModel> Cuentas { get; set; }
        public decimal Balance => Cuentas.Sum(c => c.Balance);
    }
}
