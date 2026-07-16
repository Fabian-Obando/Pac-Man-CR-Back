namespace PacMan.API.DTOs
{
    public class LobbyCambiarEstadoDTO
    {
        public int UsuarioId { get; set; }

        public string EstadoJugador { get; set; } = string.Empty;
    }
}