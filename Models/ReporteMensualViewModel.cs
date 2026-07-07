namespace Appres.Models
{
    public class ReporteMensualViewModel
    {
        public IEnumerable<ReporteMensualModel> TransaccionesPorMes {  get; set; }

        public decimal Ingresos => TransaccionesPorMes.Sum(x => x.Ingresos);
        public decimal Gastos => TransaccionesPorMes.Sum(x => x.Gastos);
        public decimal Total => Ingresos - Gastos;
        public int Año { get; set; }
    }
}
