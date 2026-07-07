using System.Security.Claims;

namespace Appres.Services
{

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
