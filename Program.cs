using Appres.Models;
using Appres.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);
/// <summary>
/// Política global que obliga a que las acciones requieran usuario autenticado.
/// </summary>
/// <remarks>
/// Se aplica mediante un filtro global en MVC (<see cref="AuthorizeFilter"/>). Algunas acciones usan
/// explícitamente <see cref="AllowAnonymousAttribute"/> cuando deben estar accesibles sin autenticación
/// (por ejemplo, páginas de login/registro).
/// </remarks>
var politicaAutenticacion = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

// Filtro global que aplica la política de autenticación por defecto.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter(politicaAutenticacion));
});

/// <summary>
/// Permite acceder al HttpContext desde servicios inyectados (p. ej. <see cref="IUsuariosService"/> y <c>ReportesService</c>).
/// </summary>
/// <remarks>
/// Registrar <see cref="IHttpContextAccessor"/> es necesario para leer claims del usuario en servicios que no son controladores.
/// </remarks>
builder.Services.AddHttpContextAccessor();

/// <summary>
/// Registro de repositorios y servicios de dominio.
/// </summary>
/// <remarks>
/// Estos repositorios usan Dapper/SqlClient para acceder a la base de datos y son consumidos por controladores y servicios.
/// No forman parte del subsistema de Identity; reciben un <c>usuarioId</c> cuando deben filtrar por propietario.
/// </remarks>
builder.Services.AddTransient<IRepositorioTipoCuentas, RepositorioTipoCuentas>();
builder.Services.AddTransient<IUsuariosService, UsuariosService>();
builder.Services.AddTransient<IRepositorioCuentas, RepositorioCuentas>();
builder.Services.AddTransient<IRepositorioCategorias, RepositorioCategorias>();
builder.Services.AddTransient<IRepositorioTransacciones,  RepositorioTransacciones>();
builder.Services.AddTransient<IReportesService, ReportesService>();
builder.Services.AddTransient<IRepositorioUsuarios, RepositorioUsuarios>();

/// <summary>
/// Registro del UserStore personalizado que implementa las interfaces de Identity (<c>IUserStore</c>, etc.).
/// </summary>
/// <remarks>
/// - <c>UsuarioStored</c> es el adaptador que conecta <see cref="UserManager{TUser}"/> con la persistencia propia
///   (implementada por <see cref="IRepositorioUsuarios"/>). Identity delega en el UserStore las operaciones CRUD
///   sobre la entidad usuario (crear, buscar por email, obtener hash de password, actualizar password, ...).
/// - Registrar el UserStore en DI permite que los componentes de Identity lo utilicen sin conocer la implementación concreta.
/// </remarks>
builder.Services.AddTransient<IUserStore<UsuarioModel>, UsuarioStored>();
// Nota: se podría registrar Identity completo con AddIdentity<UsuarioModel, IdentityRole>() si se necesitara soporte de roles.
//builder.Services.AddIdentity<UsuarioModel, IdentityRole>().AddDefaultTokenProviders().AddUserStore<UsuarioStored>();

/// <summary>
/// Configuración mínima de Identity para gestionar usuarios y tokens.
/// </summary>
/// <remarks>
/// - <c>AddIdentityCore&lt;UsuarioModel&gt;()</c> añade los servicios principales de Identity (validación de contraseñas, token providers, etc.)
///   pero no registra todas las infraestructuras de UI/roles por defecto.
/// - <c>AddErrorDescriber&lt;MensajesErrorIdentity&gt;()</c> sustituye los mensajes de error por versiones en español/localizadas.
/// - <c>AddDefaultTokenProviders()</c> añade proveedores de tokens usados para reset de contraseña, confirmación por email, etc.
/// - El hashing de contraseñas, validaciones y la generación/validación de tokens las implementan los componentes de Identity
///   (por ejemplo <c>IPasswordHasher</c>, validadores y los token providers). El UserStore solo persiste/recupera datos necesarios
///   (email, passwordHash, campos normalizados).
/// </remarks>
builder.Services.AddIdentityCore<UsuarioModel>().AddErrorDescriber<MensajesErrorIdentity>().AddDefaultTokenProviders();

/// <summary>
/// Configuración de autenticación basada en cookies usando el esquema de Identity.
/// </summary>
/// <remarks>
/// - Se define el esquema de aplicación usando <see cref="IdentityConstants.ApplicationScheme"/> para que SignInManager
///   y las APIs de Identity trabajen con el mismo esquema de cookie.
/// - Se configura la ruta de login para redirigir automáticamente usuarios no autenticados.
/// - <see cref="SignInManager{TUser}"/> se registra manualmente para permitir iniciar sesión desde controladores/services.
/// </remarks>
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignOutScheme = IdentityConstants.ApplicationScheme;
}).AddCookie(IdentityConstants.ApplicationScheme, options =>
{
    options.LoginPath = "/Usuarios/Login";
});
builder.Services.AddTransient<SignInManager<UsuarioModel>>();

/// <summary>
/// Configuración de AutoMapper con el perfil de mapeos definido en <c>AutoMapperProfiles</c>.
/// </summary>
builder.Services.AddAutoMapper(cfg =>
{
}, typeof(AutoMapperProfiles).Assembly);

/// <summary>
/// Servicio encargado de enviar correos (p. ej. enlace de restablecimiento de contraseña generado por Identity).
/// </summary>
builder.Services.AddTransient<IServicioEmail, ServicioEmail>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

/// <summary>
/// Registra el middleware de autenticación y autorización.
/// </summary>
/// <remarks>
/// - <c>UseAuthentication</c> habilita la lectura/validación del principal (cookie) y permite que <c>HttpContext.User</c> esté poblado.
/// - <c>UseAuthorization</c> aplica las políticas y atributos [Authorize]/[AllowAnonymous] declarados en controladores/acciones.
/// </remarks>
app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "login",
    pattern: "",
    defaults: new { controller = "Usuarios", action = "Login" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

app.Run();
