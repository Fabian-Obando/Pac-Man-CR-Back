namespace PacMan.API.DTOs
{
    public class RecompensaRespuestaDTO
        {
            public int RecompensaId { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public string Descripcion { get; set; } = string.Empty;
            public int OroOtorgado { get; set; }
        }
}
