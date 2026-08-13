namespace PacMan.API.Email
{
    namespace PacMan.API.Email
    {
        public interface IEmailService
        {
            Task<bool> EnviarCorreoAsync(
                string destino,
                string asunto,
                string html);

            Task<bool> EnviarCorreoVerificacionAsync(
                string destino,
                string nombre,
                string enlace);

            Task<bool> EnviarRecuperacionAsync(
                string destino,
                string nombre,
                string enlace);
        }
    }
}
