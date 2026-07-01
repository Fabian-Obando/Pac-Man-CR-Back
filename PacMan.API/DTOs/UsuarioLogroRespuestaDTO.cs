namespace PacMan.API.DTOs
{
    public class UsuarioLogroRespuestaDTO
        {
            public int UsuarioLogroId { get; set; }
            public int UsuarioId { get; set; }
            public int LogroId { get; set; }
            public DateTime FechaDesbloqueo { get; set; }
        }
}
