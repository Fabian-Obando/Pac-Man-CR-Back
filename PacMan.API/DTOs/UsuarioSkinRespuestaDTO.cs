namespace PacMan.API.DTOs
{
    public class UsuarioSkinRespuestaDTO
        {
            public int UsuarioSkinId { get; set; }
            public int UsuarioId { get; set; }
            public int SkinId { get; set; }
            public bool Equipada { get; set; }
            public DateTime FechaObtencion { get; set; }
        }
}
