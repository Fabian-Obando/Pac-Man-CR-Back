using Microsoft.Extensions.Options;
using PacMan.API.Email.PacMan.API.Email;
using System.Net;
using System.Net.Mail;

namespace PacMan.API.Email
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task<bool> EnviarCorreoAsync(
            string destino,
            string asunto,
            string html)
        {
            try
            {
                using MailMessage mensaje = new MailMessage();

                mensaje.From = new MailAddress(
                    _settings.From,
                    _settings.DisplayName);

                mensaje.To.Add(destino);

                mensaje.Subject = asunto;

                mensaje.Body = html;

                mensaje.IsBodyHtml = true;

                mensaje.Priority = MailPriority.Normal;

                using SmtpClient smtp = new SmtpClient(
                    _settings.Host,
                    _settings.Port);

                smtp.EnableSsl = _settings.EnableSsl;

                smtp.UseDefaultCredentials = false;

                smtp.Credentials = new NetworkCredential(
                    _settings.Username,
                    _settings.Password);

                smtp.DeliveryMethod =
                    SmtpDeliveryMethod.Network;

                smtp.Timeout = 30000;

                await smtp.SendMailAsync(mensaje);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("========================================");
                Console.WriteLine("ERROR ENVIANDO CORREO");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine("========================================");

                return false;
            }
        }

        public async Task<bool> EnviarCorreoVerificacionAsync(
            string destino,
            string nombre,
            string enlace)
        {
            string html =
                EmailTemplates.CorreoBienvenida(
                    nombre,
                    enlace);

            return await EnviarCorreoAsync(
                destino,
                "Bienvenido a Pac-Man CR - Verifica tu cuenta",
                html);
        }

        public async Task<bool> EnviarRecuperacionAsync(
            string destino,
            string nombre,
            string enlace)
        {
            string html =
                EmailTemplates.RecuperarPassword(
                    nombre,
                    enlace);

            return await EnviarCorreoAsync(
                destino,
                "Recuperación de contraseña - Pac-Man CR",
                html);
        }
    }
}