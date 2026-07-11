using Appres.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Appres.Services
{
    /// <summary>
    /// Implementación de <see cref="IRepositorioTransacciones"/> que utiliza Dapper y <see cref="SqlConnection"/> para acceder a SQL Server.
    /// </summary>
    /// <remarks>
    /// - Usa consultas parametrizadas y procedimientos almacenados (cuando procede) para realizar operaciones contra la base de datos.
    /// - Dapper se encarga de mapear el resultado de las consultas a los modelos POCO (por ejemplo <c>TransaccionModel</c>).
    /// - Este repositorio forma parte de la capa de dominio/persistencia; no pertenece a ASP.NET Core Identity. Las responsabilidades
    ///   de Identity (gestión de usuarios, hashing de contraseñas, generación de tokens, creación de principal/claims) las realizan
    ///   los componentes de Identity y el UserStore. Aquí se espera recibir un <c>usuarioId</c> válido (por ejemplo obtenido a través
    ///   de <see cref="IUsuariosService"/> que lee las claims del <c>HttpContext.User</c>) para filtrar datos por propietario.
    /// </remarks>
    public interface IRepositorioTransacciones
    {
        Task Actualizar(TransaccionModel transaccion, decimal montoAnterior, int cuentaIdAnterior);
        Task Borrar(int id);
        Task Crear(TransaccionModel transaccion);
        Task<IEnumerable<ReporteSemanalModel>> ObtenerTransaccionesPorSemana(TransaccionesPorUsuarioModel transacciones);
        Task<IEnumerable<TransaccionModel>> ObtenerTransaccionesPorCuenta(TransaccionesPorCuentaModel transacciones);
        Task<IEnumerable<TransaccionModel>> ObtenerTransaccionesPorUsuario(TransaccionesPorUsuarioModel transacciones);
        Task<TransaccionModel> ObtenerTransaccionPorId(int id, int usuarioId);
        Task<IEnumerable<ReporteMensualModel>> ObtenerTransaccionesPorMes(int usuarioId, int año);
    }
    public class RepositorioTransacciones : IRepositorioTransacciones
    {
        private readonly string connectionString;

        public RepositorioTransacciones(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<TransaccionModel> ObtenerTransaccionPorId(int id, int usuarioId)
        {
            using var connection = new SqlConnection(connectionString);
            var transaccion = await connection.QueryFirstOrDefaultAsync<TransaccionModel>("select transacciones.*, cat.tipoTransaccionId from transacciones inner join categorias cat on cat.id = transacciones.categoriaId where transacciones.id = @Id and transacciones.usuarioId = @UsuarioId", new { id, usuarioId });
            return transaccion;
        }

        public async Task Crear(TransaccionModel transaccion)
        {
            using var connection = new SqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>("transaccionesInsertar", new { UsuarioId = transaccion.UsuarioId, FechaTransaccion = transaccion.FechaTransaccion, Monto = transaccion.Monto, CategoriaId = transaccion.CategoriaId, CuentaId = transaccion.CuentaId, Nota = transaccion.Nota });
            transaccion.Id = id;
        }

        public async Task Actualizar(TransaccionModel transaccion, decimal montoAnterior, int cuentaAnteriorId)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("transaccionesActualizar",
                new
                {
                    transaccion.Id,
                    transaccion.FechaTransaccion,
                    transaccion.CategoriaId,
                    transaccion.Nota,
                    transaccion.Monto,
                    transaccion.CuentaId,
                    montoAnterior,
                    cuentaAnteriorId
                }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task Borrar(int id)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("transaccionesBorrar", new { Id = id }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<TransaccionModel>> ObtenerTransaccionesPorCuenta(TransaccionesPorCuentaModel transacciones)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<TransaccionModel>(@"select t.id, t.monto, t.fechaTransaccion, t.nota, c.nombre as categoria, c.tipoTransaccionId, q.nombre as cuenta from transacciones t inner join categorias c on c.id = t.categoriaId inner join cuentas q on q.id = t.cuentaId where t.cuentaId = @CuentaId and t.usuarioId = @UsuarioId and t.fechaTransaccion between @FechaInicio and @FechaFin", transacciones);
        }

        public async Task<IEnumerable<TransaccionModel>> ObtenerTransaccionesPorUsuario(TransaccionesPorUsuarioModel transacciones)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<TransaccionModel>(@"select t.id, t.monto, t.fechaTransaccion, t.nota, c.nombre as categoria, c.tipoTransaccionId, q.nombre as cuenta from transacciones t inner join categorias c on c.id = t.categoriaId inner join cuentas q on q.id = t.cuentaId where t.usuarioId = @UsuarioId and t.fechaTransaccion between @FechaInicio and @FechaFin order by t.fechaTransaccion desc", transacciones);
        }

        public async Task<IEnumerable<ReporteSemanalModel>> ObtenerTransaccionesPorSemana(TransaccionesPorUsuarioModel transacciones)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<ReporteSemanalModel>(@"select DATEDIFF(d, @fechaInicio, t.fechaTransaccion) / 7 + 1 as semana, SUM(t.monto) as monto, c.tipoTransaccionId from transacciones t inner join  categorias c on c.id = t.categoriaId where t.usuarioId = @usuarioId and fechaTransaccion between @fechaInicio and @fechaFin group by DATEDIFF(d, @fechaInicio, t.fechaTransaccion) / 7 + 1, c.tipoTransaccionId", transacciones);
        }

        public async Task<IEnumerable<ReporteMensualModel>> ObtenerTransaccionesPorMes(int usuarioId, int año)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<ReporteMensualModel>(@"select MONTH(fechaTransaccion) as mes, SUM(t.monto) as monto, c.tipoTransaccionId from transacciones t inner join  categorias c on c.id = t.categoriaId where t.usuarioId = @usuarioId and YEAR(fechaTransaccion) = @año group by MONTH(fechaTransaccion), c.tipoTransaccionId", new {usuarioId, año});
        }
    }
}
