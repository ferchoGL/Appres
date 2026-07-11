using Appres.Models;
using Appres.Services;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Appres.Controllers
{
    /// <summary>
    /// Controlador responsable de las operaciones CRUD sobre las cuentas del usuario autenticado.
    /// </summary>
    /// <remarks>
    /// - Todas las acciones requieren autenticación gracias al atributo <see cref="AuthorizeAttribute"/> aplicado a la clase.
    /// - Obtiene el identificador del usuario actual mediante <see cref="IUsuariosService"/>, que lee las claims del
    ///   <c>HttpContext</c>. 
    /// - La persistencia y consultas de cuentas se realizan a través de <see cref="IRepositorioCuentas"/> y
    ///   <see cref="IRepositorioTipoCuentas"/>; estos repositorios son independientes de Identity y se encargan
    ///   exclusivamente de datos de dominio (cuentas, tipos de cuenta, transacciones, etc.).
    /// - En esta solución el UserStore personalizado es <c>UsuarioStored</c>, que conecta ASP.NET Core Identity con 
    /// la capa de persistencia (implementada por <see cref="IRepositorioUsuarios"/>). 
    /// </remarks>
    [Authorize]
    public class CuentasController : Controller
    {
        private readonly IRepositorioTipoCuentas RepositorioTipoCuentas;
        private readonly IUsuariosService UsuariosService;
        private readonly IRepositorioCuentas RepositorioCuentas;
        private readonly IMapper Mapper;
        private readonly IRepositorioTransacciones RepositorioTransacciones;
        private readonly IReportesService ReportesService;
        public CuentasController(IRepositorioTipoCuentas repositorioTipoCuentas, IUsuariosService usuariosService, IRepositorioCuentas repositorioCuentas, IMapper mapper, IRepositorioTransacciones repositorioTransacciones, IReportesService reportesService)
        {
            this.RepositorioTipoCuentas = repositorioTipoCuentas;
            this.UsuariosService = usuariosService;
            this.RepositorioCuentas = repositorioCuentas;
            this.Mapper = mapper;
            this.RepositorioTransacciones = repositorioTransacciones;
            this.ReportesService = reportesService;
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerTiposCuentas(int usuarioId)
        {
            var tipoCuentas = await RepositorioTipoCuentas.Obtener(usuarioId);//Lista de tipoCuentas
            return tipoCuentas.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));
        }

        public async Task<IActionResult> Index()
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();

            var cuentas = await RepositorioCuentas.Buscar(usuarioId);
            var modelo = cuentas.GroupBy(x => x.TipoCuenta).Select(grupo => new IndiceCuentasViewModel
            {
                TipoCuenta = grupo.Key,
                Cuentas = grupo.AsEnumerable()
            }).ToList();

            return View(modelo);
        }

        public async Task<IActionResult> Crear()
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var modelo = new CuentaCreacionViewModel();
            modelo.TiposCuentas = await ObtenerTiposCuentas(usuarioId);
            return View(modelo);
        }
        [HttpPost]
        public async Task<IActionResult> Crear(CuentaCreacionViewModel cuentaVM)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var tipoCuentas = await RepositorioTipoCuentas.Obtener(usuarioId);

            if (tipoCuentas == null)
            {
                RedirectToAction("NoEncontrado", "Home");
            }

            if (!ModelState.IsValid)
            {
                cuentaVM.TiposCuentas = await ObtenerTiposCuentas(usuarioId);
                return View(cuentaVM);
            }

            await RepositorioCuentas.Crear(cuentaVM);
            return RedirectToAction("Index", "Cuentas");

        }

        public async Task<IActionResult> Editar(int id)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var cuenta = await RepositorioCuentas.ObtenerCuentaPorId(id, usuarioId);
            if (cuenta == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            var modelo = Mapper.Map<CuentaCreacionViewModel>(cuenta);

            modelo.TiposCuentas = await ObtenerTiposCuentas(usuarioId);
            return View(modelo);
        }
        [HttpPost]
        public async Task<IActionResult> Editar(CuentaCreacionViewModel cuentaVM)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var cuenta = await RepositorioCuentas.ObtenerCuentaPorId(cuentaVM.Id, usuarioId);
            if (cuenta == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            var tipoCuenta = await RepositorioTipoCuentas.ObtenerCuentaPorId(cuentaVM.TipoCuentaId, usuarioId);
            if (tipoCuenta == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            await RepositorioCuentas.Actualizar(cuentaVM);
            return RedirectToAction("Index", "Cuentas");
        }

        public async Task<IActionResult> Borrar(int id)
        {

            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var cuenta = await RepositorioCuentas.ObtenerCuentaPorId(id, usuarioId);

            if (cuenta is null)
            {
                return RedirectToAction("NoEncontrado,Home");
            }

            return View(cuenta);

        }
        [HttpPost]
        public async Task<IActionResult> BorrarCuenta(int id)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var cuenta = await RepositorioCuentas.ObtenerCuentaPorId(id, usuarioId);
            if (cuenta == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            await RepositorioCuentas.Borrar(id);
            return RedirectToAction("Index", "Cuentas");
        }

        public async Task<IActionResult> Detalles(int id, int mes, int año)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            
            var cuenta = await RepositorioCuentas.ObtenerCuentaPorId(id, usuarioId);
            if (cuenta == null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            ViewBag.Cuenta = cuenta.Nombre;
            var modelo = await ReportesService.ObtenerReportePorCuenta( mes, año, id, usuarioId, ViewBag);
            
            return View(modelo);
        }
    }
}
