namespace PacMan.API.DTOs
{
    public class UsuarioEventoRespuestaDTO
        {
            public int UsuarioEventoId { get; set; }
            public int UsuarioId { get; set; }
            public int EventoId { get; set; }
            public DateTime FechaParticipacion { get; set; }
            public bool RecompensaReclamada { get; set; }
        }
}
