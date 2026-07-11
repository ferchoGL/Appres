using Appres.Models;
using Appres.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appres.Controllers
{
    /// <summary>
    /// Controlador para gestionar las operaciones CRUD sobre categorías.
    /// </summary>
    /// <remarks>
    /// - El controlador está protegido por el atributo <see cref="AuthorizeAttribute"/> a nivel de clase,
    ///   por lo que requiere un usuario autenticado para la mayoría de las acciones.
    /// - Utiliza <see cref="IRepositorioCategorias"/> para las operaciones de acceso a datos relacionadas con
    ///   las categorías (consulta, creación, actualización y borrado).
    /// - Obtiene el identificador del usuario actual mediante <see cref="IUsuariosService"/>. 
    /// - Este controlador no interactúa con el "UserStore" directamente; en su lugar, confía en <see cref="IUsuariosService"/>
    ///   para exponer la información del usuario autenticado. 
    /// </remarks>
    [Authorize]
    public class CategoriasController : Controller
    {
        private readonly IRepositorioCategorias RepositorioCategorias;
        private readonly IUsuariosService UsuariosService;

        public CategoriasController(IRepositorioCategorias repositorioCategorias, IUsuariosService usuariosService)
        {
            this.RepositorioCategorias = repositorioCategorias;
            this.UsuariosService = usuariosService;
        }

        /// <summary>
        /// Lista paginada de categorías del usuario autenticado.
        /// </summary>
        /// <param name="paginacion">Parámetros de paginación (página y records por página).</param>
        /// <remarks>
        /// - Calcula el total de registros para rellenar los metadatos de paginación.
        /// </remarks
        public async Task<IActionResult> Index(PaginacionViewModel paginacion)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var categorias = await RepositorioCategorias.ObtenerCategoria(usuarioId, paginacion);
            var totalCategorias = await RepositorioCategorias.Contar(usuarioId);
            var respuestaPaginacion = new PaginacionRespuesta<CategoriaModel>
            {
                Elementos = categorias,
                Pagina = paginacion.Pagina,
                RecordsPorPagina = paginacion.RecordsPorPagina,
                CantidadTotalRecords= totalCategorias,
                BaseURL = Url.Action()
            };
            return View(respuestaPaginacion);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CategoriaModel categoria)
        {
            if (!ModelState.IsValid)
            {
                return View(categoria);
            }
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            categoria.UsuarioId = usuarioId;
            await RepositorioCategorias.Crear(categoria);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(int id)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var categoria = await RepositorioCategorias.ObtenerPorId(id, usuarioId);
            if (categoria is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(categoria);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(CategoriaModel categoria)
        {
            if (!ModelState.IsValid)
            {
                return View(categoria);
            }
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            categoria.UsuarioId = usuarioId;
            await RepositorioCategorias.Actualizar(categoria);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Borrar(int id)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var categoria = await RepositorioCategorias.ObtenerPorId(id, usuarioId);
            if (categoria is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(categoria);
        }

        [HttpPost]
        public async Task<IActionResult> BorrarCategoria(int id)
        {
            var usuarioId = UsuariosService.ObtenerUsuarioId();
            var categoria = await RepositorioCategorias.ObtenerPorId(id, usuarioId);
            if (categoria is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            await RepositorioCategorias.Borrar(id);
            return RedirectToAction("Index");

        }
    }
}
