namespace Appres.Models
{
    public class TransaccionActualizarViewModel : TransaccionViewModel  
    {
        public decimal MontoAnterior { get; set; }
        public int CuentaIdAnterior { get; set; }
        public string UrlRetorno { get; set; }
    }
}
