namespace PacMan.API.DTOs
{
    public class HistorialFrutaRespuestaDTO
        {
            public int HistorialFrutaId { get; set; }
            public int UsuarioId { get; set; }
            public int FrutaId { get; set; }
            public DateTime FechaConsumo { get; set; }
        }
}
