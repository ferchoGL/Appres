using Appres.Models;
using Appres.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);
var politicaAutenticacion = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter(politicaAutenticacion));
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<IRepositorioTipoCuentas, RepositorioTipoCuentas>();
builder.Services.AddTransient<IUsuariosService, UsuariosService>();
builder.Services.AddTransient<IRepositorioCuentas, RepositorioCuentas>();
builder.Services.AddTransient<IRepositorioCategorias, RepositorioCategorias>();
builder.Services.AddTransient<IRepositorioTransacciones,  RepositorioTransacciones>();
builder.Services.AddTransient<IReportesService, ReportesService>();
builder.Services.AddTransient<IRepositorioUsuarios, RepositorioUsuarios>();
builder.Services.AddTransient<IUserStore<UsuarioModel>, UsuarioStored>();
//builder.Services.AddIdentity<UsuarioModel, IdentityRole>().AddDefaultTokenProviders().AddUserStore<UsuarioStored>();
builder.Services.AddIdentityCore<UsuarioModel>().AddErrorDescriber<MensajesErrorIdentity>().AddDefaultTokenProviders();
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
builder.Services.AddAutoMapper(cfg =>
{
}, typeof(AutoMapperProfiles).Assembly);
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
