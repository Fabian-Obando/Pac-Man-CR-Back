namespace PacMan.API.DTOs
{
    public class ReportesJugadorRespuestaDTO
        {
            public int ReporteId { get; set; }
            public int UsuarioReportadoId { get; set; }
            public int UsuarioReportaId { get; set; }
            public string Motivo { get; set; } = string.Empty;
            public DateTime FechaReporte { get; set; }
            public string Estado { get; set; } = string.Empty;
        }
}
