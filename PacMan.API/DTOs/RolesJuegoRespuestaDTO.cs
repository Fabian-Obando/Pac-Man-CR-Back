namespace PacMan.API.DTOs
{
    public class RolesJuegoRespuestaDTO
        {
            public int RolId { get; set; }
            public string NombreRol { get; set; } = string.Empty;
            public string? Descripcion { get; set; }
        }
}
