using Appres.Models;
using Appres.Services;
using AutoMapper;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Abstractions;
using System.Data;
using System.Reflection;
using System.Threading.Tasks;

namespace Appres.Controllers
{
    /// <summary>
    /// Controlador encargado de generar vistas y exportaciones relacionadas con las transacciones del usuario autenticado.
    /// </summary>
    /// <remarks>
    /// - Todas las acciones requieren un usuario autenticado gracias al atributo <see cref="AuthorizeAttribute"/>.
    /// - Los repositorios (por ejemplo <see cref="IRepositorioTransacciones"/>, <see cref="IRepositorioCuentas"/>)
    ///   son responsables de la persistencia de datos de dominio y no dependen directamente de Identity.
    /// </remarks>
    [Authorize]
    public class TransaccionesController : Controller
    {
        private readonly IUsuariosService UsuariosService;
        private readonly IRepositorioTransacciones RepositorioTransacciones;
        private readonly IRepositorioCuentas RepositorioCuentas;
        private readonly IRepositorioCategorias RepositorioCategorias;
        private readonly IMapper Mapper;
        private readonly IReportesService ReportesService;


        public TransaccionesController(IUsuariosService usuariosService, IRepositorioTransacciones repositorioTransacciones, IRepositorioCuentas repositorioCuentas, IRepositorioCategorias repositorioCategorias, IMapper mapper, IReportesService reportesService)
        {
            this.UsuariosService = usuariosService;
            this.RepositorioTransacciones = repositorioTransacciones;
            this.RepositorioCuentas = repositorioCuentas;
            this.RepositorioCategorias = repositorioCategorias;
            this.Mapper = mapper;
            this.ReportesService = reportesService;
        }


        public IActionResult Cancelar(string urlRetorno)
        {
            if (string.IsNullOrEmpty(urlRetorno))
            {
                return RedirectToAction("Index");
            }
            else
            {
                return LocalRedirect(urlRetorno);

            }
        }

        /// <summary>
        /// Muestra el reporte diario de transacciones para un mes y año concretos.
        /// </summary>
        public async Task<IActionResult> Index(int mes, int año)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var modelo = await ReportesService.ObtenerReportePorDia(mes, año, usuarioId, ViewBag);
            ViewBag.UrlRetorno = HttpContext.Request.Path + HttpContext.Request.QueryString;

            return View(modelo);
        }

        public async Task<IActionResult> Semanal(int mes, int año)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            IEnumerable<ReporteSemanalModel> transacciones = await ReportesService.ObtenerReporteSemanal(mes, año, usuarioId, ViewBag);
            var transaccionesAgrupadas = transacciones.GroupBy(x => x.Semana).Select(x => new ReporteSemanalModel()
            {
                Semana = x.Key,
                Ingresos = x.Where(x => x.TipoTransaccionId == TipoOperacionModel.Ingreso).Select(x => x.Monto).FirstOrDefault(),
                Gastos = x.Where(x => x.TipoTransaccionId == TipoOperacionModel.Gasto).Select(x => x.Monto).FirstOrDefault()
            }).ToList();

            if (mes <= 0 || mes > 12 || año <= 1900)
            {
                var hoy = DateTime.Today;
                año = hoy.Year;
                mes = hoy.Month;
            }
            var fechaReferencia = new DateTime(año, mes, 1);
            var mesCorrespondiente = Enumerable.Range(1, fechaReferencia.AddMonths(1).AddDays(-1).Day);
            var semanasCorrespondiente = mesCorrespondiente.Chunk(7).ToList();

            for (int i = 0; i < semanasCorrespondiente.Count(); i++)
            {
                var semana = i + 1;
                var fechaInicio = new DateTime(año, mes, semanasCorrespondiente[i].First());
                var fechaFin = new DateTime(año, mes, semanasCorrespondiente[i].Last());
                var semanaCorrespondiente = transaccionesAgrupadas.FirstOrDefault(x => x.Semana == semana);

                if (semanaCorrespondiente is null)
                {
                    transaccionesAgrupadas.Add(new ReporteSemanalModel()
                    {
                        Semana = semana,
                        FechaInicio = fechaInicio,
                        FechaFin = fechaFin
                    });
                }
                else
                {
                    semanaCorrespondiente.FechaInicio = fechaInicio;
                    semanaCorrespondiente.FechaFin = fechaFin;
                }
            }

            transaccionesAgrupadas = transaccionesAgrupadas.OrderByDescending(x => x.Semana).ToList();

            var modelo = new ReporteSemanalViewModel();
            modelo.TransaccionesPorSemana = transaccionesAgrupadas;
            modelo.FechaReferencia = fechaReferencia;

            return View(modelo);
        }

        public async Task<IActionResult> Mensual(int año)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();

            if (año <= 1900)
            {
                año = DateTime.Today.Year;
            }

            var transacciones = await RepositorioTransacciones.ObtenerTransaccionesPorMes(usuarioId, año);
            var transaccionesAgrupadas = transacciones.GroupBy(x => x.Mes).Select(x => new ReporteMensualModel()
            {
                Mes = x.Key,
                Ingresos = x.Where(x => x.TipoTransaccionId == TipoOperacionModel.Ingreso).Select(x => x.Monto).FirstOrDefault(),
                Gastos = x.Where(x => x.TipoTransaccionId == TipoOperacionModel.Gasto).Select(x => x.Monto).FirstOrDefault()
            }).ToList();

            for (int mes = 1; mes <= 12; mes++)
            {
                var transaccion = transaccionesAgrupadas.FirstOrDefault(x => x.Mes == mes);
                var fechaReferencia = new DateTime(año, mes, 1);
                if (transaccion is null)
                {
                    transaccionesAgrupadas.Add(new ReporteMensualModel()
                    {
                        Mes = mes,
                        FechaReferencia = fechaReferencia
                    });
                }
                else
                {
                    transaccion.FechaReferencia = fechaReferencia;
                }
            }

            transaccionesAgrupadas = transaccionesAgrupadas.OrderByDescending(x => x.Mes).ToList();
            var modelo = new ReporteMensualViewModel()
            {
                Año = año,
                TransaccionesPorMes = transaccionesAgrupadas
            };

            return View(modelo);
        }

        public IActionResult Excel()
        {

            return View();
        }

        public async Task<FileResult> ExportarReporteMensual(int mes, int año)
        {
            var fechaInicio = new DateTime(año, mes, 1);
            var fechaFin = fechaInicio.AddMonths(1).AddDays(-1);
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var transacciones = await RepositorioTransacciones.ObtenerTransaccionesPorUsuario(new TransaccionesPorUsuarioModel() { UsuarioId = usuarioId, FechaInicio = fechaInicio, FechaFin = fechaFin });
            var nombreArchivo = $"Appres - {fechaInicio.ToString("MMM yyyy")}.xlsx";
            return GenerarExcel(nombreArchivo, transacciones);

        }

        public async Task<FileResult> ExportarReporteAnual(int año)
        {
            var fechaInicio = new DateTime(año, 1, 1);
            var fechaFin = fechaInicio.AddYears(1).AddDays(-1);
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var transacciones = await RepositorioTransacciones.ObtenerTransaccionesPorUsuario(new TransaccionesPorUsuarioModel() { UsuarioId = usuarioId, FechaInicio = fechaInicio, FechaFin = fechaFin });
            var nombreArchivo = $"Appres - {fechaInicio.ToString("yyyy")}.xlsx";
            return GenerarExcel(nombreArchivo, transacciones);

        }

        public async Task<FileResult> ExportarTodo()
        {
            var fechaInicio = new DateTime(1999, 1, 1);
            var fechaFin = fechaInicio.AddYears(100);
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var transacciones = await RepositorioTransacciones.ObtenerTransaccionesPorUsuario(new TransaccionesPorUsuarioModel() { UsuarioId = usuarioId, FechaInicio = fechaInicio, FechaFin = fechaFin });
            var nombreArchivo = $"Appres - {DateTime.Today.ToString("dd-MMM-yyyy")}.xlsx";
            return GenerarExcel(nombreArchivo, transacciones);

        }

        /// <summary>
        /// Genera un <see cref="FileResult"/> con el contenido Excel para las transacciones proporcionadas.
        /// </summary>
        /// <remarks>
        /// - Esta lógica puede extraerse a un servicio si se desea reutilizar o aislar la generación de archivos.
        /// - Utiliza ClosedXML para crear un workbook a partir de un DataTable.
        /// </remarks>
        private FileResult GenerarExcel(string nombreArchivo, IEnumerable<TransaccionModel> transacciones)
        {
            DataTable dataTable = new DataTable("Transacciones");
            dataTable.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("Fecha"),
                new DataColumn("Cuenta"),
                new DataColumn("Categoría"),
                new DataColumn("Nota"),
                new DataColumn("Monto"),
                new DataColumn("Ingreso / Gasto")
            });

            foreach (var transaccion in transacciones)
            {
                dataTable.Rows.Add(transaccion.FechaTransaccion,
                    transaccion.Cuenta,
                    transaccion.Categoria,
                    transaccion.Nota,
                    transaccion.Monto,
                    transaccion.TipoTransaccionId
                    );
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dataTable);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vdn.openxmlformats-officedocuments.spreadsheetml.sheet", nombreArchivo);
                }
            }
        }

        /// <summary>
        /// Devuelve transacciones en formato apto para el calendario entre dos fechas.
        /// </summary>
        /// <returns>JSON con los eventos del calendario.</returns>
        public IActionResult Calendario()
        {
            return View();
        }

        public async Task<JsonResult> ObtenerTransaccionesCalendario(DateTime start, DateTime end)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var transacciones = await RepositorioTransacciones.ObtenerTransaccionesPorUsuario(new TransaccionesPorUsuarioModel() { UsuarioId = usuarioId, FechaInicio = start, FechaFin = end });
            var transaccionesCalendario = transacciones.Select(transaccion => new CalendarioModel()
            {
                Title = transaccion.Monto.ToString("N"),
                Start = transaccion.FechaTransaccion.ToString("yyyy-MM-dd"),
                End = transaccion.FechaTransaccion.ToString("yyyy-MM-dd"),
                Color = transaccion.TipoTransaccionId == TipoOperacionModel.Gasto ? "red" : null
            });

            return Json(transaccionesCalendario);
        }

        public async Task<IActionResult> ObtenerTransaccionesPorFecha(DateTime fecha)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var transacciones = await RepositorioTransacciones.ObtenerTransaccionesPorUsuario(new TransaccionesPorUsuarioModel() { UsuarioId = usuarioId, FechaInicio = fecha, FechaFin = fecha });
            return Json(transacciones);
        }

        public async Task<IActionResult> Crear()
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var model = new TransaccionViewModel();
            model.Cuentas = await ObtenerCuentas(usuarioId);
            var categorias = await ObtenerCategorias(usuarioId, model.TipoTransaccionId);
            model.Categorias = categorias;
            return View(model);
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerCuentas(int usuarioId)
        {
            var cuentas = await RepositorioCuentas.Buscar(usuarioId);
            return cuentas.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerCategorias(int usuarioId, TipoOperacionModel tipoOperacion)
        {
            var categorias = await RepositorioCategorias.ObtenerCategoriaPorOperacion(usuarioId, tipoOperacion);
            return categorias.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));
        }

        /// <summary>
        /// Endpoint que devuelve las categorías para el tipo de operación enviado (usado por AJAX).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ObtenerCategorias([FromBody] TipoOperacionModel tipoOperacion)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var categorias = await ObtenerCategorias(usuarioId, (TipoOperacionModel)tipoOperacion);
            return Ok(categorias);
        }

        /// <summary>
        /// Crea una nueva transacción validando cuentas y categorías pertenezcan al usuario autenticado.
        /// </summary>
        /// <remarks>
        /// - Convierte el monto a negativo para gastos antes de persistir.
        /// - Verifica existencia de la cuenta y categoría asociadas al usuario para prevenir acciones sobre recursos de otros usuarios.
        /// </remarks>
        [HttpPost]
        public async Task<IActionResult> Crear(TransaccionViewModel model)
        {

            var usuarioId = UsuariosService.ObtenerUsuarioId();
            if (!ModelState.IsValid)
            {
                model.Cuentas = await ObtenerCuentas(usuarioId);
                model.Categorias = await ObtenerCategorias(usuarioId, model.TipoTransaccionId); ;
                return View(model);
            }

            var cuenta = await RepositorioCuentas.ObtenerCuentaPorId(model.CuentaId, usuarioId);
            if (cuenta is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var categoria = await RepositorioCategorias.ObtenerPorId(model.CategoriaId, usuarioId);
            if (categoria is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            model.UsuarioId = usuarioId;

            if (model.TipoTransaccionId == TipoOperacionModel.Gasto)
            {
                model.Monto *= -1;
            }

            await RepositorioTransacciones.Crear(model);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id, string urlRetorno = null)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var transaccion = await RepositorioTransacciones.ObtenerTransaccionPorId(id, usuarioId);
            if (transaccion is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            var model = Mapper.Map<TransaccionActualizarViewModel>(transaccion);

            if (model.TipoTransaccionId == TipoOperacionModel.Gasto)
            {
                model.MontoAnterior = model.Monto * -1;
            }
            else
            {
                model.MontoAnterior = model.Monto;
            }

            model.CuentaIdAnterior = model.CuentaId;
            model.Cuentas = await ObtenerCuentas(usuarioId);
            model.Categorias = await ObtenerCategorias(usuarioId, model.TipoTransaccionId);
            model.UrlRetorno = urlRetorno;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(TransaccionActualizarViewModel model)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            if (!ModelState.IsValid)
            {
                model.Cuentas = await ObtenerCuentas(usuarioId);
                model.Categorias = await ObtenerCategorias(usuarioId, model.TipoTransaccionId); ;
                return View(model);
            }

            var cuenta = await RepositorioCuentas.ObtenerCuentaPorId(model.CuentaId, usuarioId);
            if (cuenta is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var categoria = await RepositorioCategorias.ObtenerPorId(model.CategoriaId, usuarioId);
            if (categoria is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var transaccion = Mapper.Map<TransaccionModel>(model);

            if (model.TipoTransaccionId == TipoOperacionModel.Gasto)
            {
                transaccion.Monto *= -1;
            }
            else
            {
                transaccion.Monto = model.Monto;
            }

            await RepositorioTransacciones.Actualizar(transaccion, model.MontoAnterior, model.CuentaIdAnterior);
            if (string.IsNullOrEmpty(model.UrlRetorno))
            {
                return RedirectToAction("Index");
            }
            else
            {
                return LocalRedirect(model.UrlRetorno);

            }
        }

        [HttpPost]
        public async Task<IActionResult> Borrar(int id, string urlRetorno = null)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var transaccion = await RepositorioTransacciones.ObtenerTransaccionPorId(id, usuarioId);
            if (transaccion is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            await RepositorioTransacciones.Borrar(id);

            if (string.IsNullOrEmpty(urlRetorno))
            {
                return RedirectToAction("Index");
            }
            else
            {
                return LocalRedirect(urlRetorno);

            }
        }
    }
}