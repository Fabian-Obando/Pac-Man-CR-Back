namespace PacMan.API.DTOs
{
    public class MapaRespuestaDTO
        {
            public int MapaId { get; set; }
            public string NombreMapa { get; set; } = string.Empty;
            public string? Descripcion { get; set; }
            public int NivelComplejidad { get; set; }
        }
}
