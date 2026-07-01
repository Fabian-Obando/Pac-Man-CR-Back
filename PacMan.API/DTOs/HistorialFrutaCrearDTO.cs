namespace PacMan.API.DTOs
{
    public class HistorialFrutaCrearDTO
        {
            public int UsuarioId { get; set; }
            public int FrutaId { get; set; }
            public DateTime FechaConsumo { get; set; }
        }
}
