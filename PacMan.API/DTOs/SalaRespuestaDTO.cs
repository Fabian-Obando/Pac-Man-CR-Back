namespace PacMan.API.DTOs
{

    public class SalaRespuestaDTO
    {
        public int SalaId { get; set; }

        public string CodigoSala { get; set; } = string.Empty;

        public int JugadorCreadorId { get; set; }

        public string NombreCreador { get; set; } = string.Empty;

        public string EstadoSala { get; set; } = string.Empty;

        public int JugadoresActuales { get; set; }

        public int MaxJugadores { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}