namespace PacMan.API.DTOs
{
    /* =========================================================
       LOGRO DESBLOQUEADO DEL USUARIO

       Combina:
       UsuarioLogro
       +
       Logro

       Para que el Front no tenga que realizar varias
       consultas para conocer el nombre y descripción.
    ========================================================= */

    public class UsuarioLogroDetalleDTO
    {
        public int UsuarioLogroId { get; set; }

        public int UsuarioId { get; set; }

        public int LogroId { get; set; }

        public string NombreLogro { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public int RecompensaOro { get; set; }

        public DateTime FechaDesbloqueo { get; set; }
    }
}