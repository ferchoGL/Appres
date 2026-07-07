namespace Appres.Models
{
    public class ReporteMensualModel
    {
        public int Mes { get; set; } 
        public DateTime FechaReferencia { get; set; }
        public decimal Monto { get; set; }
        public TipoOperacionModel TipoTransaccionId { get; set; }
        public decimal Ingresos { get; set; }
        public decimal Gastos { get; set; }

    }
}
