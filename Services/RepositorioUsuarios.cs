using Appres.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Appres.Services
{
    public interface IRepositorioUsuarios
    {
        Task ActualizarContraseña(UsuarioModel usuario);
        Task<UsuarioModel> BuscarUsuarioPorEmail(string email);
        Task<int> CrearUsuario(UsuarioModel usuario);
    }
    public class RepositorioUsuarios : IRepositorioUsuarios
    {
        private readonly string connectionString;

        public RepositorioUsuarios(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> CrearUsuario(UsuarioModel usuario)
        {
            using var connection = new SqlConnection(connectionString);
            var usuarioId = await connection.QuerySingleAsync<int>(@"insert into usuarios(email, emailNormalizado, passwordHash) values (@Email, @EmailNormalizado, @PasswordHash); select SCOPE_IDENTITY();", usuario);
            await connection.ExecuteAsync("DatosPorDefecto", new { usuarioId }, commandType: System.Data.CommandType.StoredProcedure);
            return usuarioId;

        }

        public async Task<UsuarioModel> BuscarUsuarioPorEmail(string emailNormalizado)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QuerySingleOrDefaultAsync<UsuarioModel>(@"select * from usuarios where emailNormalizado = @EmailNormalizado", new { EmailNormalizado = emailNormalizado });
        }

        public async Task ActualizarContraseña(UsuarioModel usuario)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(@"update usuarios set passwordHash = @PasswordHash where id = @Id", usuario);

        }
    }

}