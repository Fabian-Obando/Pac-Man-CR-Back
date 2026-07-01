namespace PacMan.API.DTOs
{
    public class ReportesJugadorActualizarDTO
        {
            public int UsuarioReportadoId { get; set; }
            public int UsuarioReportaId { get; set; }
            public string Motivo { get; set; } = string.Empty;
            public DateTime FechaReporte { get; set; }
            public string Estado { get; set; } = string.Empty;
        }
}
