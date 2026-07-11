using Appres.Models;
using Appres.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace Appres.Controllers
{
    /// <summary>
    /// Controlador responsable de las operaciones relacionadas con cuentas de usuario:
    /// registro, inicio de sesión, cierre de sesión y recuperación de contraseña.
    /// </summary>
    /// <remarks>
    /// Este controlador usa las abstracciones de ASP.NET Core Identity:
    /// - <see cref="UserManager{TUser}"/>: gestor de usuarios que delega la persistencia a un <c>UserStore</c>
    ///   (por ejemplo el que provee EF Core cuando se configura con <c>AddIdentity</c>). <see cref="UserManager{TUser}"/>
    ///   es responsable de operaciones como crear usuarios, generar tokens (reset password) y comprobar/almacenar datos
    ///   relacionados con la identidad (password hashing, claims, etc.).
    /// - <see cref="SignInManager{TUser}"/>: maneja el proceso de autenticación, creación de principal/claims y
    ///   gestión de cookies (sign-in/sign-out). Internamente utiliza los servicios de Identity y el scheme de autenticación
    ///   configurado en la aplicación.
    /// 
    /// Observación sobre el "UserStore":
    /// - El <c>UserStore</c> es la implementación concreta que realiza las operaciones de lectura/escritura en la tienda
    ///   de usuarios (base de datos). No aparece explícitamente en este controlador, pero <see cref="UserManager{TUser}"/>
    ///   lo utiliza internamente. En proyectos típicos con EF Core el <c>UserStore</c> se registra al configurar Identity
    ///   y depende de EF Core para acceder a la base de datos.
    /// </remarks>
    public class UsuariosController : Controller
    {
        private readonly UserManager<UsuarioModel> UserManager;
        private readonly SignInManager<UsuarioModel> SignInManager;
        private readonly IServicioEmail servicioEmail;

        public UsuariosController(UserManager<UsuarioModel> userManager, SignInManager<UsuarioModel> signInManager, IServicioEmail servicioEmail)
        {
            this.UserManager = userManager;
            this.SignInManager = signInManager;
            this.servicioEmail = servicioEmail;
        }

        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Registro()
        {
            return View();
        }

        /// <summary>
        /// Procesa el envío del formulario de registro.
        /// </summary>
        /// <remarks>
        /// Utiliza <see cref="UserManager{TUser}.CreateAsync"/> para crear la entidad de usuario y
        /// delega el hashing de la contraseña al subsistema de Identity (IPasswordHasher).
        /// Si la creación es satisfactoria se realiza el sign-in mediante <see cref="SignInManager{TUser}.SignInAsync"/>.
        /// Identity espera que las contraseñas se almacenen como un hash. Nunca se guarda la contraseña en texto plano.
        /// </remarks>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = new UsuarioModel()
            {
                Email = model.Email
            };

            var resultado = await UserManager.CreateAsync(usuario, password: model.Password);

            if (resultado.Succeeded)
            {
                await SignInManager.SignInAsync(usuario, isPersistent: true);
                return RedirectToAction("Index", "Transacciones");
            }
            else
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);

            }

        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return RedirectToAction("Index", "Transacciones");
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Procesa el envío del formulario de inicio de sesión.
        /// </summary>
        /// <remarks>
        /// Usa <see cref="SignInManager{TUser}.PasswordSignInAsync"/> para validar credenciales y crear la cookie de autenticación.
        /// </remarks>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var resultado = await SignInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                return RedirectToAction("Index", "Transacciones");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Nombre de usuario o contraseña incorrecta");
                return View(model);
            }

        }

        [AllowAnonymous]
        public IActionResult RecuperarPassword(string mensaje = "")
        {
            ViewBag.Mensaje = mensaje;
            return View();
        }

        /// <summary>
        /// Inicia el flujo de recuperación de contraseña: genera un token y envía un enlace por correo.
        /// </summary>
        /// <remarks>
        /// - Busca el usuario por email mediante <see cref="UserManager{TUser}.FindByEmailAsync"/>.
        /// - Genera un token con <see cref="UserManager{TUser}.GeneratePasswordResetTokenAsync"/>,
        ///   que depende del proveedor de tokens de Identity.
        /// - Codifica el token para que pueda viajar en la URL (<see cref="WebEncoders.Base64UrlEncode"/>).
        /// - Construye un enlace usando <see cref="Url.Action"/> y llama a <see cref="IServicioEmail.EnviarEmailCambioPassword"/>.
        /// 
        /// Nota: por seguridad la respuesta no revela si el email existe o no en el sistema; siempre muestra el mismo mensaje.
        /// </remarks>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> RecuperarPassword(RecuperarPasswordViewModel model)
        {
            var mensaje = "Proceso concluido, si el email corresponde con el de tu usuario recibirás un correo con las instrucciones para recuperar tu contraseña";
            ViewBag.Mensaje = mensaje;
            ModelState.Clear();
            var usuario = await UserManager.FindByEmailAsync(model.Email);
            if (usuario is null)
            {
                return View();
            }
            var codigo = await UserManager.GeneratePasswordResetTokenAsync(usuario);
            var codigoBase64 = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(codigo));
            var enlace = Url.Action("Recuperar", "Usuarios", new { codigo = codigoBase64 }, protocol: Request.Scheme);
            await servicioEmail.EnviarEmailCambioPassword(model.Email, enlace);
            return View();
        }

        [AllowAnonymous]
        public IActionResult Recuperar(string codigo = null)
        {
            if (codigo is null)
            {
                var mensaje = "Codigo no encontrado";
                return RedirectToAction("RecuperarPassword", new {mensaje});
            }

            var model = new RecuperarViewModel();
            model.CodigoReset = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(codigo));
            return View(model);
        }

        /// <summary>
        /// Procesa la petición de cambio de contraseña usando el token recibido por email.
        /// </summary>
        /// <remarks>
        /// Llama a <see cref="UserManager{TUser}.ResetPasswordAsync"/>, que valida el token y aplica la nueva contraseña
        /// (incluye el hashing correspondiente). Si la operación falla, añade los errores al <see cref="ModelState"/>.
        /// </remarks>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Recuperar(RecuperarViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var usuario = await UserManager.FindByEmailAsync(model.Email);
            if (usuario is null)
            {
                return RedirectToAction("PasswordCambiado");
            }
            var resultado = await UserManager.ResetPasswordAsync(usuario, model.CodigoReset, model.Password);

            if (resultado.Succeeded)
            {
                return RedirectToAction("PasswordCambiado");
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [AllowAnonymous]
        public IActionResult PasswordCambiado()
        {
            return View();
        }
    }
}
