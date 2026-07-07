using Appres.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Appres.Services
{
    public interface IRepositorioCuentas
    {
        Task Actualizar(CuentaCreacionViewModel cuentaVM);
        Task<IEnumerable<CuentaModel>> Buscar(int usuarioId);
        Task Crear(CuentaModel cuentaModel);
        Task<CuentaModel> ObtenerCuentaPorId(int id, int usuarioId);
        Task Borrar(int id);
    }
    public class RepositorioCuentas : IRepositorioCuentas
    {
        private readonly string connectionString;

        public RepositorioCuentas(IConfiguration configuration)
        {

            connectionString = configuration.GetConnectionString("DefaultConnection");

        }

        public async Task Crear(CuentaModel cuentaModel)
        {
            using var connection = new SqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>("insert into cuentas (nombre, tipoCuentaId, balance, descripcion) values (@Nombre, @TipoCuentaId, @Balance, @Descripcion) select SCOPE_IDENTITY();", cuentaModel);
            cuentaModel.Id = id;
        }

        public async Task<IEnumerable<CuentaModel>> Buscar(int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<CuentaModel>("select cuentas.id, cuentas.nombre, cuentas.balance, tc.nombre as tipoCuenta from cuentas inner join tipoCuentas tc on tc.id = cuentas.tipoCuentaId where tc.usuarioId =@UsuarioId order by tc.orden", new { UsuarioId = usuarioId });
        }

        public async Task<CuentaModel> ObtenerCuentaPorId(int id, int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<CuentaModel>("select cuentas.id, cuentas.nombre, cuentas.balance, cuentas.descripcion,cuentas.tipoCuentaId from cuentas inner join tipoCuentas tc on tc.id = cuentas.tipoCuentaId where tc.usuarioId = @UsuarioId and cuentas.id = @Id order by tc.orden", new { usuarioId, id });
        }

        public async Task Actualizar(CuentaCreacionViewModel cuentaVM)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("update cuentas set nombre = @Nombre, balance = @Balance, descripcion = @Descripcion, tipoCuentaId = @TipoCuentaId where id = @Id", cuentaVM);
        }

        public async Task Borrar(int id)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("delete cuentas where id = @Id", new { Id = id });
        }
    }
}
