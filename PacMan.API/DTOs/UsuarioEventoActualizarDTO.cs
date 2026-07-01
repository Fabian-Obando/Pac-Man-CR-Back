namespace PacMan.API.DTOs
{
    public class UsuarioEventoActualizarDTO
        {
            public int UsuarioId { get; set; }
            public int EventoId { get; set; }
            public DateTime FechaParticipacion { get; set; }
            public bool RecompensaReclamada { get; set; }
        }
}
