using System.Net;
using System.Net.Mail;

namespace Appres.Services
{
    /// <summary>
    /// Implementación simple de <see cref="IServicioEmail"/> que utiliza <see cref="SmtpClient"/> para enviar mensajes.
    /// </summary>
    /// <remarks>
    /// - Lee la configuración SMTP desde <see cref="IConfiguration"/> (se esperan las claves:
    ///   <c>CONFIGURACIONES_EMAIL:EMAIL</c>, <c>CONFIGURACIONES_EMAIL:PASSWORD</c>,
    ///   <c>CONFIGURACIONES_EMAIL:HOST</c> y <c>CONFIGURACIONES_EMAIL:PUERTO</c>).
    /// - No gestiona reintentos ni colas; la llamada a <see cref="EnviarEmailCambioPassword"/> delega directamente
    ///   en <see cref="SmtpClient.SendMailAsync"/>, por lo que cualquier excepción que lance el cliente SMTP
    ///   (p. ej. <c>SmtpException</c>) se propagará a quien invoque el método.
    /// - En escenarios productivos puede ser preferible usar un servicio de envío asíncrono o externalizar esta responsabilidad
    ///   a un proveedor especializado (SendGrid, Mailgun, etc.).
    /// - Este servicio se utiliza por ejemplo en <c>UsuariosController.RecuperarPassword</c> para enviar el enlace
    ///   de recuperación generado tras invocar <c>UserManager.GeneratePasswordResetTokenAsync</c>.
    /// - ASP.NET Core Identity es quien genera el token de restablecimiento y valida dicho token cuando el usuario intenta
    ///   restablecer la contraseña; <see cref="ServicioEmail"/> sólo entrega el enlace al usuario final.
    /// </remarks>
    public interface IServicioEmail
    {
        Task EnviarEmailCambioPassword(string receptor, string enlace);
    }

    public class ServicioEmail : IServicioEmail
    {
        private readonly IConfiguration configuration;

        public ServicioEmail(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task EnviarEmailCambioPassword(string receptor, string enlace)
        {
            var email = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:EMAIL");
            var password = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:PASSWORD");
            var host = configuration.GetValue<string>("CONFIGURACIONES_EMAIL:HOST");
            var puerto = configuration.GetValue<int>("CONFIGURACIONES_EMAIL:PUERTO");

            var cliente = new SmtpClient(host, puerto);
            cliente.EnableSsl = true;
            cliente.UseDefaultCredentials = false;

            cliente.Credentials = new NetworkCredential(email, password);
            var emisor = email;
            var subjet = "Ha olvidado su contraseña?";
            var contenidoHTML = $@"<p>Para cambiar su contraseña haga clic en el siguiente enlace:</p><p><a href='{enlace}'>Cambiar contraseña</a></p><p>Atte:<br>Appres</p>";
            using var mensaje = new MailMessage(emisor, receptor, subjet, contenidoHTML);
            mensaje.IsBodyHtml = true;
            await cliente.SendMailAsync(mensaje);


        }
    }
}
