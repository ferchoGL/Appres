using Microsoft.AspNetCore.Mvc;
using Appres.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using Appres.Services;
using Microsoft.AspNetCore.Authorization;

namespace Appres.Controllers
{
    /// <summary>
    /// Controlador para gestionar los tipos de cuenta del usuario autenticado.
    /// </summary>
    /// <remarks>
    /// - Todas las acciones requieren que el usuario esté autenticado gracias a <see cref="AuthorizeAttribute"/>.
    /// - Este controlador no interactúa directamente con ASP.NET Core Identity para crear o validar usuarios.
    ///   En su lugar obtiene el identificador del usuario autenticado mediante <see cref="IUsuariosService"/>, que
    ///   lee las claims del <c>HttpContext</c> (normalmente pobladas por ASP.NET Core Identity durante el sign-in).
    /// - Los repositorios de dominio usados en este controlador (por ejemplo <see cref="IRepositorioTipoCuentas"/>) son agnósticos
    ///   a Identity: manejan datos de negocio (tipos de cuentas) y usan el identificador del usuario para filtrar/asegurar
    ///   que cada operación afecte únicamente a los recursos pertenecientes al propietario.
    /// </remarks>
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

        /// <summary>
        /// Procesa la creación de un nuevo tipo de cuenta asociado al usuario autenticado.
        /// </summary>
        /// <remarks>
        /// - Antes de crear comprueba si ya existe un tipo de cuenta con el mismo nombre para ese usuario y añade
        ///   un error de modelo si es necesario.
        /// - Se fija el <c>UsuarioId</c> del tipo de cuenta para evitar que un usuario cree recursos en nombre de otro.
        /// </remarks>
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

        /// <summary>
        /// Acción usada por validación remota para comprobar si ya existe un tipo de cuenta con el mismo nombre.
        /// </summary>
        /// <returns>JSON con mensaje de error o <c>true</c> si no existe.</returns>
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

        /// <summary>
        /// Actualiza el orden de los tipos de cuenta para el usuario autenticado.
        /// </summary>
        /// <returns>Ok si se aplicó el nuevo orden; <c>Forbid</c> si alguno de los ids no pertenece al usuario.</returns>
        /// <remarks>
        /// - Valida que los ids enviados pertenezcan al usuario autenticado para evitar manipulación maliciosa desde el cliente.
        /// </remarks>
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
