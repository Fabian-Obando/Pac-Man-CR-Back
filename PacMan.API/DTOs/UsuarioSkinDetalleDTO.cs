namespace PacMan.API.DTOs
{
    public class UsuarioSkinDetalleDTO
    {
        public int UsuarioSkinId { get; set; }

        public int UsuarioId { get; set; }

        public int SkinId { get; set; }

        public string NombreSkin { get; set; } = string.Empty;

        public string TipoPersonaje { get; set; } = string.Empty;

        public bool Equipada { get; set; }

        public DateTime FechaObtencion { get; set; }
    }
}