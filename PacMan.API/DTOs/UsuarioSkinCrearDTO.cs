namespace PacMan.API.DTOs
{
    public class UsuarioSkinCrearDTO
        {
            public int UsuarioId { get; set; }
            public int SkinId { get; set; }
            public bool Equipada { get; set; }
            public DateTime FechaObtencion { get; set; }
        }
}
