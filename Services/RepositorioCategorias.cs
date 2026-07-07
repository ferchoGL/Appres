using Appres.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Appres.Services
{
    public interface IRepositorioCategorias
    {
        Task Actualizar(CategoriaModel categoria);
        Task Borrar(int id);
        Task<int> Contar(int usuarioId);
        Task Crear(CategoriaModel categoria);
        Task<IEnumerable<CategoriaModel>> ObtenerCategoria(int usuarioId, PaginacionViewModel paginacion);
        Task<IEnumerable<CategoriaModel>> ObtenerCategoriaPorOperacion(int usuarioId, TipoOperacionModel tipoOperacion);
        Task<CategoriaModel> ObtenerPorId(int id, int usuarioId);
    }
    public class RepositorioCategorias : IRepositorioCategorias
    {
        private readonly string connectionString;

        public RepositorioCategorias(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Crear(CategoriaModel categoria)
        {
            using var connection = new SqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>(@"insert into categorias(nombre, tipoTransaccionId, usuarioId) values (@Nombre, @TipoTransaccionId, @UsuarioId) select SCOPE_IDENTITY();", categoria);
            categoria.Id = id;
        }

        public async Task<IEnumerable<CategoriaModel>> ObtenerCategoria(int usuarioId, PaginacionViewModel paginacion)
        {
            using var connection = new SqlConnection(connectionString);
            Console.WriteLine($"Página: {paginacion.Pagina}");
            Console.WriteLine($"RecordsPorPagina: {paginacion.RecordsPorPagina}");
            Console.WriteLine($"Salto: {paginacion.SaltoRecords}");
            return await connection.QueryAsync<CategoriaModel>($"select * from categorias where usuarioId = @UsuarioId ORDER BY nombre OFFSET {paginacion.SaltoRecords} ROWS FETCH NEXT {paginacion.RecordsPorPagina} ROWS ONLY", new { UsuarioId = usuarioId });
        }

        public async Task<int> Contar(int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.ExecuteScalarAsync<int>($"select count(*) from categorias where usuarioId = @UsuarioId", new { UsuarioId = usuarioId });
        }

        public async Task<IEnumerable<CategoriaModel>> ObtenerCategoriaPorOperacion(int usuarioId, TipoOperacionModel tipoOperacion)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryAsync<CategoriaModel>("select * from categorias where usuarioId = @UsuarioId and tipoTransaccionId = @TipoTransaccionId", new { UsuarioId = usuarioId, TipoTransaccionId = tipoOperacion });
        }

        public async Task<CategoriaModel> ObtenerPorId(int id, int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<CategoriaModel>("select * from categorias where id = @Id and usuarioId = @UsuarioId", new { Id = id, UsuarioId = usuarioId });
        }

        public async Task Actualizar(CategoriaModel categoria)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("update categorias set nombre = @Nombre, tipoTransaccionId = @TipoTransaccionId where id = @Id", categoria);
        }

        public async Task Borrar(int id)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("delete categorias where id = @Id", new { Id = id });
        }
    }
}
