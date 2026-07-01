namespace PacMan.API.DTOs
{
    public class InventarioJugadorRespuestaDTO
        {
            public int InventarioId { get; set; }
            public int UsuarioId { get; set; }
            public string TipoObjeto { get; set; } = string.Empty;
            public string NombreObjeto { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public DateTime FechaObtencion { get; set; }
        }
}
