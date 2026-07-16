namespace PacMan.API.DTOs
{
    public class JugadorLobbyRespuestaDTO
    {
        public int ParticipanteId { get; set; }

        public int? UsuarioId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public int RolId { get; set; }

        public string NombreRol { get; set; } = string.Empty;

        public bool EsBot { get; set; }

        public int PuntosPartida { get; set; }

        public string EstadoJugador { get; set; } = string.Empty;

        public bool EsCreador { get; set; }
    }
}