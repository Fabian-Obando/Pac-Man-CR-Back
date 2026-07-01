namespace PacMan.API.DTOs
{
    public class RecompensaActualizarDTO
        {
            public string Nombre { get; set; } = string.Empty;
            public string Descripcion { get; set; } = string.Empty;
            public int OroOtorgado { get; set; }
        }
}
