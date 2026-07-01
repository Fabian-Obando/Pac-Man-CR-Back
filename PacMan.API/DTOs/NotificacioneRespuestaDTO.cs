namespace PacMan.API.DTOs
{
    public class NotificacioneRespuestaDTO
        {
            public int NotificacionId { get; set; }
            public int UsuarioId { get; set; }
            public string Titulo { get; set; } = string.Empty;
            public string Mensaje { get; set; } = string.Empty;
            public bool Leida { get; set; }
            public DateTime FechaCreacion { get; set; }
        }
}
