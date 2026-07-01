namespace PacMan.API.DTOs
{
    public class HistorialAccesoRespuestaDTO
        {
            public int AccesoId { get; set; }
            public int UsuarioId { get; set; }
            public DateTime FechaIngreso { get; set; }
            public string? DireccionIp { get; set; }
            public string? Dispositivo { get; set; }
            public string? SistemaOperativo { get; set; }
        }
}
