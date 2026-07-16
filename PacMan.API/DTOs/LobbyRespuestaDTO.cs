namespace PacMan.API.DTOs
{
    public class LobbyRespuestaDTO
    {
        public int SalaId { get; set; }

        public int? PartidaId { get; set; }

        public string CodigoSala { get; set; } = string.Empty;

        public int JugadorCreadorId { get; set; }

        public string EstadoSala { get; set; } = string.Empty;

        public string EstadoPartida { get; set; } = string.Empty;

        public int JugadoresActuales { get; set; }

        public int MaxJugadores { get; set; }

        public int? MapaId { get; set; }

        public string NombreMapa { get; set; } = string.Empty;

        public int? DificultadId { get; set; }

        public string NombreDificultad { get; set; } = string.Empty;

        public bool TodosListos { get; set; }

        public List<JugadorLobbyRespuestaDTO> Jugadores { get; set; } = new();
    }
}