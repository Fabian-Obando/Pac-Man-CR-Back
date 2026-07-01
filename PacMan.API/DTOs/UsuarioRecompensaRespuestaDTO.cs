namespace PacMan.API.DTOs
{
    public class UsuarioRecompensaRespuestaDTO
        {
            public int UsuarioRecompensaId { get; set; }
            public int UsuarioId { get; set; }
            public int RecompensaId { get; set; }
            public DateTime FechaObtencion { get; set; }
        }
}
