namespace Appres.Models
{
    public class ReporteTransaccionesModel
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public IEnumerable<TransaccionesPorFechaModel> TransaccionesPorFecha { get; set; }

        public decimal BalanceDepositos => TransaccionesPorFecha.Sum(x => x.BalanceDepositos);
        public decimal BalanceRetiros => TransaccionesPorFecha.Sum(x => x.BalanceRetiros);
        public decimal BalanceTotal => BalanceDepositos - BalanceRetiros;

        public class TransaccionesPorFechaModel
        {
            public DateTime FechaTransaccion { get; set; }
            public IEnumerable<TransaccionModel> Transacciones { get; set; }
            public decimal BalanceDepositos => Transacciones.Where(x => x.TipoTransaccionId == TipoOperacionModel.Ingreso).Sum(x => x.Monto);
            public decimal BalanceRetiros => Transacciones.Where(x => x.TipoTransaccionId == TipoOperacionModel.Gasto).Sum(x => x.Monto);
        }
    }
}
