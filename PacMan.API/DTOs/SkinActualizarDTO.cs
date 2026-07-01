namespace PacMan.API.DTOs
{
    public class SkinActualizarDTO
        {
            public string NombreSkin { get; set; } = string.Empty;
            public string? Descripcion { get; set; }
            public string TipoPersonaje { get; set; } = string.Empty;
            public int PrecioOro { get; set; }
            public bool Activa { get; set; } = true;
        }
}
