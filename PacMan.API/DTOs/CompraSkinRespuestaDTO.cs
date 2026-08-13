namespace PacMan.API.DTOs
{
    public class CompraSkinRespuestaDTO
    {
        public string Mensaje { get; set; } = string.Empty;

        public int UsuarioId { get; set; }

        public int SkinId { get; set; }

        public int OroActual { get; set; }
    }
}