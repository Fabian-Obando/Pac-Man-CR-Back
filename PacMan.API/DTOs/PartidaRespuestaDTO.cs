namespace PacMan.API.DTOs
{
    public class PartidaRespuestaDTO
        {
            public int PartidaId { get; set; }
            public int SalaId { get; set; }
            public int MapaId { get; set; }
            public int DificultadId { get; set; }
            public DateTime? FechaInicio { get; set; }
            public DateTime? FechaFin { get; set; }
            public string EstadoPartida { get; set; } = string.Empty;
            public int? GanadorId { get; set; }
        }
}
