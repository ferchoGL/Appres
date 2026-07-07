using System.Net;
using System.Net.Mail;

namespace Appres.Services
{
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
