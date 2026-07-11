using Appres.Models;
using System.Web.Mvc;

namespace Appres.Services
{
    /// <summary>
    /// Implementación del servicio de reportes que combina consultas a repositorios para construir modelos
    /// consumibles por las vistas (diario, semanal, mensual) y prepara metadatos de navegación.
    /// </summary>
    /// <remarks>
    /// - Este servicio actúa como capa de orquestación entre los repositorios de dominio (<see cref="IRepositorioTransacciones"/>,
    ///   <see cref="IRepositorioCuentas"/>) y los controladores que presentan reportes.
    /// - No realiza validación de permisos por sí mismo; asume que los controladores han obtenido el <c>usuarioId</c>
    ///   adecuado (vía <see cref="IUsuariosService"/>) antes de invocar sus métodos. Los repositorios filtran por ese usuario.
    /// </remarks>
    public interface IReportesService
    {
        Task<ReporteTransaccionesModel> ObtenerReportePorDia(int mes, int año, int usuarioId, dynamic ViewBag);
        Task<ReporteTransaccionesModel> ObtenerReportePorCuenta(int mes, int año, int id, int usuarioId, dynamic ViewBag);
        (DateTime fechaInicio, DateTime fechaFin) IniciarFechas(int mes, int año);
        Task<IEnumerable<ReporteSemanalModel>> ObtenerReporteSemanal(int mes, int año, int usuarioId, dynamic ViewBag);
    }

    public class ReportesService : IReportesService
    {
        private readonly IRepositorioTransacciones RepositorioTransacciones;
        private readonly IRepositorioCuentas RepositorioCuentas;
        private readonly HttpContext HttpContext;

        public ReportesService(IRepositorioTransacciones repositorioTransacciones, IRepositorioCuentas repositorioCuentas, IHttpContextAccessor httpContext)
        {
            this.RepositorioTransacciones = repositorioTransacciones;
            this.RepositorioCuentas = repositorioCuentas;
            this.HttpContext = httpContext.HttpContext;
        }
        public async Task<ReporteTransaccionesModel> ObtenerReportePorCuenta(int mes, int año, int id, int usuarioId, dynamic ViewBag)
        {
            var cuenta = await RepositorioCuentas.ObtenerCuentaPorId(id, usuarioId);

            (DateTime fechaInicio, DateTime fechaFin) = IniciarFechas(mes, año);

            var transacciones = await RepositorioTransacciones.ObtenerTransaccionesPorCuenta(new TransaccionesPorCuentaModel { CuentaId = id, UsuarioId = usuarioId, FechaInicio = fechaInicio, FechaFin = fechaFin });

            var modelo = TransaccionesPorFecha(fechaInicio, fechaFin, transacciones);

            NavegacionTransaccionesPorFecha(ViewBag, fechaInicio);

            return modelo;
        }

        public async Task<ReporteTransaccionesModel> ObtenerReportePorDia(int mes, int año, int usuarioId, dynamic ViewBag)
        {
            (DateTime fechaInicio, DateTime fechaFin) = IniciarFechas(mes, año);

            var transacciones = await RepositorioTransacciones.ObtenerTransaccionesPorUsuario(new TransaccionesPorUsuarioModel { UsuarioId = usuarioId, FechaInicio = fechaInicio, FechaFin = fechaFin });

            var modelo = TransaccionesPorFecha(fechaInicio, fechaFin, transacciones);

            NavegacionTransaccionesPorFecha(ViewBag, fechaInicio);

            return modelo;
        }

        public async Task<IEnumerable<ReporteSemanalModel>> ObtenerReporteSemanal(int mes, int año, int usuarioId, dynamic ViewBag)
        {
            (DateTime fechaInicio, DateTime fechaFin) = IniciarFechas(mes, año);
           
            var modelo = await RepositorioTransacciones.ObtenerTransaccionesPorSemana(new TransaccionesPorUsuarioModel() { UsuarioId = usuarioId, FechaInicio = fechaInicio, FechaFin = fechaFin });

            NavegacionTransaccionesPorFecha(ViewBag, fechaInicio);

            return modelo;
        }

        private void NavegacionTransaccionesPorFecha(dynamic ViewBag, DateTime fechaInicio)
        {
            ViewBag.MesAnterior = fechaInicio.AddMonths(-1).Month;
            ViewBag.AñoAnterior = fechaInicio.AddMonths(-1).Year;
            ViewBag.MesSiguiente = fechaInicio.AddMonths(1).Month;
            ViewBag.AñoSiguiente = fechaInicio.AddMonths(1).Year;
            ViewBag.UrlRetorno = HttpContext.Request.Path + HttpContext.Request.QueryString;
        }

        private static ReporteTransaccionesModel TransaccionesPorFecha(DateTime fechaInicio, DateTime fechaFin, IEnumerable<TransaccionModel> transacciones)
        {
            var modelo = new ReporteTransaccionesModel();

            var transaccionesPorFecha = transacciones.OrderByDescending(x => x.FechaTransaccion).GroupBy(x => x.FechaTransaccion).Select(grupo => new ReporteTransaccionesModel.TransaccionesPorFechaModel
            {
                FechaTransaccion = grupo.Key,
                Transacciones = grupo.AsEnumerable()
            });

            modelo.TransaccionesPorFecha = transaccionesPorFecha;
            modelo.FechaInicio = fechaInicio;
            modelo.FechaFin = fechaFin;
            return modelo;
        }

        public (DateTime fechaInicio, DateTime fechaFin) IniciarFechas(int mes, int año)
        {
            DateTime fechaInicio;
            DateTime fechaFin;
            if (mes <= 0 || mes > 12 || año <= 1900)
            {
                var hoy = DateTime.Today;
                fechaInicio = new DateTime(hoy.Year, hoy.Month, 1);
            }
            else
            {
                fechaInicio = new DateTime(año, mes, 1);
            }
            fechaFin = fechaInicio.AddMonths(1).AddDays(-1);
            return (fechaInicio, fechaFin);
        }

    }
}
