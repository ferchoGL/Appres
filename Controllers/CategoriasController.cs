using Appres.Models;
using Appres.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appres.Controllers
{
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

        public IActionResult Prueba()
        {
            return Content("Prueba");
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
