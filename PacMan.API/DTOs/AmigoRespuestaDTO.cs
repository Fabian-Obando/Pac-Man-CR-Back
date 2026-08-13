namespace PacMan.API.DTOs
{
    public class AmigoRespuestaDTO
    {
        public int AmigoId { get; set; }

        public int UsuarioId { get; set; }

        public int UsuarioAmigoId { get; set; }

        public DateTime FechaAgregado { get; set; }

        public string EstadoAmistad { get; set; } = string.Empty;

        public int OtroUsuarioId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string? FotoPerfil { get; set; }

        public int Nivel { get; set; }

        public bool SolicitudRecibida { get; set; }
    }
}