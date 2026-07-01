namespace PacMan.API.DTOs
{
    public class UsuarioRecompensaActualizarDTO
        {
            public int UsuarioId { get; set; }
            public int RecompensaId { get; set; }
            public DateTime FechaObtencion { get; set; }
        }
}
