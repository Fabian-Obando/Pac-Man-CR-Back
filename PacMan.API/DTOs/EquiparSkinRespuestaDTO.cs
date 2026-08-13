namespace PacMan.API.DTOs
{
    public class EquiparSkinRespuestaDTO
    {
        public string Mensaje { get; set; } = string.Empty;

        public int UsuarioId { get; set; }

        public int SkinId { get; set; }

        public string NombreSkin { get; set; } = string.Empty;

        public string TipoPersonaje { get; set; } = string.Empty;
    }
}