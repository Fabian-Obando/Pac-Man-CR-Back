namespace PacMan.API.DTOs
{
    public class UsuarioBusquedaAmigoDTO
    {
        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string? FotoPerfil { get; set; }

        public int Nivel { get; set; }
    }
}