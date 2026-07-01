namespace PacMan.API.DTOs
{
    public class EventosJuegoRespuestaDTO
        {
            public int EventoId { get; set; }
            public string NombreEvento { get; set; } = string.Empty;
            public string? Descripcion { get; set; }
            public DateTime FechaInicio { get; set; }
            public DateTime FechaFin { get; set; }
            public decimal MultiplicadorOro { get; set; }
            public bool Activo { get; set; }
        }
}
