namespace PacMan.API.DTOs
{
    public class UsuarioEventoCrearDTO
        {
            public int UsuarioId { get; set; }
            public int EventoId { get; set; }
            public DateTime FechaParticipacion { get; set; }
            public bool RecompensaReclamada { get; set; }
        }
}
