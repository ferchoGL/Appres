using Microsoft.AspNetCore.Mvc;
using Appres.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using Appres.Services;
using Microsoft.AspNetCore.Authorization;

namespace Appres.Controllers
{
    [Authorize]
    public class TipoCuentasController : Controller
    {
        private readonly IRepositorioTipoCuentas RepositorioTipoCuentas;
        private readonly IUsuariosService UsuariosService;


        public TipoCuentasController(IRepositorioTipoCuentas repositorioTipoCuentas, IUsuariosService usuariosService)
        {
            RepositorioTipoCuentas = repositorioTipoCuentas;
            UsuariosService = usuariosService;
        }

        public async Task<IActionResult> Index()
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var tiposCuentas = await RepositorioTipoCuentas.Obtener(usuarioId);
            return View(tiposCuentas);
        }


        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(TipoCuentaModel tipoCuenta)
        {
            if (!ModelState.IsValid)
            {
                return View(tipoCuenta);
            }

            tipoCuenta.UsuarioId = UsuariosService.ObtenerUsuarioId();
            var existe = await RepositorioTipoCuentas.Existe(tipoCuenta.Nombre, tipoCuenta.UsuarioId);
            if (existe)
            {
                ModelState.AddModelError(nameof(tipoCuenta.Nombre), $"Ya existe un tipo de cuenta con el nombre {tipoCuenta.Nombre}.");
                return View(tipoCuenta);
            }
            await RepositorioTipoCuentas.Crear(tipoCuenta);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(int id)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var tipoCuenta = await RepositorioTipoCuentas.ObtenerCuentaPorId(id, usuarioId);

            if (tipoCuenta is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(tipoCuenta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(TipoCuentaModel tipoCuenta)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var tipoCuentas = await RepositorioTipoCuentas.ObtenerCuentaPorId(tipoCuenta.Id, usuarioId);

            if (tipoCuentas is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            await RepositorioTipoCuentas.Actualizar(tipoCuenta);
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Borrar(int id)
        {

            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var tiposCuentas = await RepositorioTipoCuentas.ObtenerCuentaPorId(id,usuarioId);

            if (tiposCuentas is null)
            {
                return RedirectToAction("NoEncontrado,Home");
            }

            return View(tiposCuentas);

        }

        [HttpPost]
        public async Task<IActionResult> BorrarTipoCuenta(int id)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var tiposCuentas = await RepositorioTipoCuentas.ObtenerCuentaPorId(id, usuarioId);

            if (tiposCuentas is null)
            {
                return RedirectToAction("NoEncontrado,Home");
            }

            await RepositorioTipoCuentas.Borrar(id);

            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> VerificarExiste(string nombre, int id)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var existe = await RepositorioTipoCuentas.Existe(nombre, usuarioId, id);
            if (existe)
            {
                return Json($"Ya existe un tipo de cuenta con el nombre {nombre}.");
            }
            return Json(true);
        }

        [HttpPost]
        public async Task<IActionResult> Ordenar([FromBody] int[] ids)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var tipoCuentas = await RepositorioTipoCuentas.Obtener(usuarioId);
            var idsTipoCuentas = tipoCuentas.Select(x => x.Id);
            var idsTipoCuentasNoPertenecenAlUsusario = ids.Except(idsTipoCuentas).ToList();
            if (idsTipoCuentasNoPertenecenAlUsusario.Count > 0)
            {
                return Forbid();
            }
            var tiposCuentasOrdenados = ids.Select((valor, indice) => new TipoCuentaModel() { Id = valor, Orden = indice + 1 }).AsEnumerable();
            await RepositorioTipoCuentas.Ordernar(tiposCuentasOrdenados);
            return Ok();
        }

    
    }
}
