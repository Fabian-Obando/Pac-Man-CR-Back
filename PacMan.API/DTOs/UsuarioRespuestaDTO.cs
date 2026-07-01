namespace PacMan.API.DTOs
{
    public class UsuarioRespuestaDTO
        {
            public int UsuarioId { get; set; }
            public string NombreUsuario { get; set; } = string.Empty;
            public string Correo { get; set; } = string.Empty;
            public string? FotoPerfil { get; set; }
            public int Nivel { get; set; }
            public int OroActual { get; set; }
            public string EstadoCuenta { get; set; } = string.Empty;
            public DateTime FechaRegistro { get; set; }
            public DateTime? UltimoAcceso { get; set; }
        }
}
