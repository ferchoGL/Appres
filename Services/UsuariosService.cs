using System.Security.Claims;

namespace Appres.Services
{
    /// <summary>
    /// Servicio ligero para obtener información del usuario actualmente autenticado desde el <see cref="HttpContext"/>.
    /// </summary>
    /// <remarks>
    /// Esta abstracción se utiliza para encapsular el acceso a <see cref="HttpContext.User"/> y facilitar
    /// la obtención del identificador del usuario desde otras capas de la aplicación (por ejemplo, páginas Razor).
    /// No realiza llamadas a la base de datos ni depende directamente de UserManager/SignInManager; en su lugar confía
    /// en que ASP.NET Core Identity (o el sistema de autenticación configurado) haya poblado las claims del usuario.
    /// </remarks>
    public interface IUsuariosService
    {
        int ObtenerUsuarioId();
    }
    public class UsuariosService : IUsuariosService
    {
        private readonly HttpContext HttpContext;

        public UsuariosService(IHttpContextAccessor httpContextAccessor)
        {
            HttpContext = httpContextAccessor.HttpContext;
        }

        public int ObtenerUsuarioId()
        {
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                var idClaim = HttpContext.User.Claims.Where(x => x.Type == ClaimTypes.NameIdentifier).FirstOrDefault();
                var id = int.Parse(idClaim.Value);  
                return id;

            }
            else
            {
                throw new ApplicationException("El usuario no está auntenticado");
            }
        }
    }
}
