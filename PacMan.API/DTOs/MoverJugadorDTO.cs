namespace PacMan.API.DTOs
{
    public class MoverJugadorDTO
    {
        public int UsuarioId { get; set; }

        public int PosicionX { get; set; }

        public int PosicionY { get; set; }

        public string Direccion { get; set; } = string.Empty;
    }
}