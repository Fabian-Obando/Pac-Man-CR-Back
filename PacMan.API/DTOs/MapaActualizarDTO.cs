namespace PacMan.API.DTOs
{
    public class MapaActualizarDTO
        {
            public string NombreMapa { get; set; } = string.Empty;
            public string? Descripcion { get; set; }
            public int NivelComplejidad { get; set; }
        }
}
