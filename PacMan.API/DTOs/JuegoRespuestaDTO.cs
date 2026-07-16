namespace PacMan.API.DTOs
{
    public class JuegoRespuestaDTO
    {
        public int PartidaId { get; set; }

        public int SalaId { get; set; }

        public string EstadoPartida { get; set; } = string.Empty;

        public int MonedasRestantes { get; set; }

        public bool PartidaFinalizada { get; set; }

        public List<JugadorJuegoDTO> Jugadores { get; set; }
            = new();
    }

    public class JugadorJuegoDTO
    {
        public int ParticipanteId { get; set; }

        public int? UsuarioId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string NombreRol { get; set; } = string.Empty;

        public bool EsBot { get; set; }

        public int PosicionX { get; set; }

        public int PosicionY { get; set; }

        public int Puntos { get; set; }

        public bool Vivo { get; set; }
    }
}