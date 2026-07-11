using Appres.Models;
using Microsoft.AspNetCore.Identity;

namespace Appres.Services
{
    /// <summary>
    /// Implementación de un "UserStore" personalizada que conecta ASP.NET Core Identity con
    /// la capa de persistencia propia representada por <see cref="IRepositorioUsuarios"/>.
    /// </summary>
    /// <remarks>
    /// Este tipo implementa las interfaces <see cref="IUserStore{TUser}"/>,
    /// - <see cref="IUserEmailStore{TUser}"/> y <see cref="IUserPasswordStore{TUser}"/>, que definen
    ///   los métodos que ASP.NET Core Identity invoca para crear, recuperar, actualizar y gestionar
    ///   la información básica del usuario (id, nombre/email, hash de contraseña, tokens, etc.).
    /// - <see cref="UserManager{TUser}"/> utiliza esta clase (el "UserStore") para persistir y leer
    ///   usuarios. Identity delega en el UserStore las operaciones concretas sobre la tienda de datos.
    /// - La persistencia la realiza <see cref="IRepositorioUsuarios"/> (implementación propia). El repositorio
    ///   es responsable de las consultas/actualizaciones en la base de datos (puede usar EF Core u otro medio).
    /// - Algunos métodos quedan sin implementar (<c>NotImplementedException</c>). Si Identity invoca esos métodos
    ///   en tiempo de ejecución la aplicación fallará; implementarlos depende de las necesidades (eliminar usuario,
    ///   confirmar email, etc.).
    /// </remarks>
    public class UsuarioStored : IUserStore<UsuarioModel>, IUserEmailStore<UsuarioModel>, IUserPasswordStore<UsuarioModel>
    {
        private readonly IRepositorioUsuarios RepositorioUsuarios;

        public UsuarioStored(IRepositorioUsuarios repositorioUsuarios)
        {
            this.RepositorioUsuarios = repositorioUsuarios;
        }

        public async Task<IdentityResult> CreateAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            user.Id = await RepositorioUsuarios.CrearUsuario(user);
            return IdentityResult.Success;
        }

        public Task<IdentityResult> DeleteAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
        }

        public async Task<UsuarioModel> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            return await RepositorioUsuarios.BuscarUsuarioPorEmail(normalizedEmail);
        }

        public Task<UsuarioModel> FindByIdAsync(string userId, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<UsuarioModel> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
        {
            return await RepositorioUsuarios.BuscarUsuarioPorEmail(normalizedUserName);
        }

        public Task<string> GetEmailAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.Email);
        }

        public Task<bool> GetEmailConfirmedAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetNormalizedEmailAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetNormalizedUserNameAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetPasswordHashAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.PasswordHash);
        }

        public Task<string> GetUserIdAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.Id.ToString());
        }

        public Task<string> GetUserNameAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.Email);
        }

        public Task<bool> HasPasswordAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task SetEmailAsync(UsuarioModel user, string email, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task SetEmailConfirmedAsync(UsuarioModel user, bool confirmed, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task SetNormalizedEmailAsync(UsuarioModel user, string normalizedEmail, CancellationToken cancellationToken)
        {
            user.EmailNormalizado = normalizedEmail;
            return Task.CompletedTask;
        }

        public Task SetNormalizedUserNameAsync(UsuarioModel user, string normalizedName, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public Task SetPasswordHashAsync(UsuarioModel user, string passwordHash, CancellationToken cancellationToken)
        {
            user.PasswordHash = passwordHash;
            return Task.CompletedTask;
        }

        public Task SetUserNameAsync(UsuarioModel user, string userName, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<IdentityResult> UpdateAsync(UsuarioModel user, CancellationToken cancellationToken)
        {
            await RepositorioUsuarios.ActualizarContraseña(user);
            return IdentityResult.Success;
        }
    }
}
