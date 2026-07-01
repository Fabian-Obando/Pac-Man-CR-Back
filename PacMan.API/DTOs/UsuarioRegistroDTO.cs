namespace PacMan.API.DTOs
{
    public class UsuarioRegistroDTO
        {
            public string NombreUsuario { get; set; } = string.Empty;
            public string Correo { get; set; } = string.Empty;
            public string Contrasena { get; set; } = string.Empty;
            public string? FotoPerfil { get; set; }
        }
}
