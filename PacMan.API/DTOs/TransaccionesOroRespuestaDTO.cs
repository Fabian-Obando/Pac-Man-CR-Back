namespace PacMan.API.DTOs
{
    public class TransaccionesOroRespuestaDTO
        {
            public int TransaccionId { get; set; }
            public int UsuarioId { get; set; }
            public int Cantidad { get; set; }
            public string TipoMovimiento { get; set; } = string.Empty;
            public string? Descripcion { get; set; }
            public DateTime FechaMovimiento { get; set; }
        }
}
