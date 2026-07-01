namespace PacMan.API.DTOs
{
    public class ParticipantesPartidumRespuestaDTO
        {
            public int ParticipanteId { get; set; }
            public int PartidaId { get; set; }
            public int? UsuarioId { get; set; }
            public int RolId { get; set; }
            public bool EsBot { get; set; }
            public int PuntosPartida { get; set; }
            public string EstadoJugador { get; set; } = string.Empty;
        }
}
