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
