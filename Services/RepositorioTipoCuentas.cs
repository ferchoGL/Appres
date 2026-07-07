using Appres.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Appres.Services
{
    public interface IRepositorioTipoCuentas
    {
        Task Actualizar(TipoCuentaModel tipoCuenta);
        Task Borrar(int id);
        Task Crear(TipoCuentaModel tipoCuenta);
        Task<bool> Existe(string nombre, int usuarioId, int id = 0);
        Task<IEnumerable<TipoCuentaModel>> Obtener(int usuarioId);
        Task<TipoCuentaModel> ObtenerCuentaPorId(int id, int usuarioId);
        Task Ordernar(IEnumerable<TipoCuentaModel> tipoCuentaOrdenados);
    }

    public class RepositorioTipoCuentas : IRepositorioTipoCuentas
    {
        private readonly string connectionString;

        public RepositorioTipoCuentas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Crear(TipoCuentaModel tipoCuenta)
        {
            using var connection = new SqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>("tipoCuentas_Insertar", new { Nombre = tipoCuenta.Nombre, usuarioId = tipoCuenta.UsuarioId }, commandType: System.Data.CommandType.StoredProcedure);
            tipoCuenta.Id = id;
            //{
            //    var query = "INSERT INTO TipoCuentas (Nombre) VALUES (@Nombre)";
            //    connection.Execute(query, new { Nombre = tipoCuenta.Nombre });
            //}
        }

        public async Task<bool> Existe(string nombre, int usuarioId, int id = 0)
        {
            using var connection = new SqlConnection(connectionString);
            var existe = await connection.QueryFirstOrDefaultAsync<int>("select 1 from tipoCuentas where Nombre = @Nombre and UsuarioId = @UsuarioId and id <> @Id", new { Nombre = nombre, UsuarioId = usuarioId, Id = id });
            return existe == 1;
        }

        public async Task<IEnumerable<TipoCuentaModel>> Obtener(int usuarioId)// Listade tipo cuentas
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<TipoCuentaModel>("select id, nombre, orden from tipoCuentas where usuarioId = @UsuarioId order by orden", new { UsuarioId = usuarioId });
        }

        public async Task Actualizar(TipoCuentaModel tipoCuenta)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("update tipoCuentas set nombre = @Nombre where id = @Id", tipoCuenta);
        }

        public async Task<TipoCuentaModel> ObtenerCuentaPorId(int id, int usuarioId)//Verificar si existe el tipocuenta
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<TipoCuentaModel>(@"select id, nombre, orden from tipoCuentas where id = @Id and usuarioId = @UsuarioId", new {id, usuarioId});
        }

        async Task IRepositorioTipoCuentas.Borrar(int id)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("delete from tipoCuentas where id = @Id", new {id});
        }

        public async Task Ordernar(IEnumerable<TipoCuentaModel> tipoCuentaOrdenados){

            var query = "update tipoCuentas set orden = @Orden where id = @Id";

            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(query, tipoCuentaOrdenados);
        }
        

    }
}
