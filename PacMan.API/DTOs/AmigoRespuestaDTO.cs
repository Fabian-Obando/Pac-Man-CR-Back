namespace PacMan.API.DTOs
{
    public class AmigoRespuestaDTO
        {
            public int AmigoId { get; set; }
            public int UsuarioId { get; set; }
            public int UsuarioAmigoId { get; set; }
            public DateTime FechaAgregado { get; set; }
            public string EstadoAmistad { get; set; } = string.Empty;
        }
}
