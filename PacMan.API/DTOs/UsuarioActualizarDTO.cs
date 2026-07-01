namespace PacMan.API.DTOs
{
    public class UsuarioActualizarDTO
        {
            public string NombreUsuario { get; set; } = string.Empty;
            public string Correo { get; set; } = string.Empty;
            public string? FotoPerfil { get; set; }
            public string EstadoCuenta { get; set; } = "Activo";
        }
}
