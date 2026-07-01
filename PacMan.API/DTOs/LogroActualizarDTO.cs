namespace PacMan.API.DTOs
{
    public class LogroActualizarDTO
        {
            public string NombreLogro { get; set; } = string.Empty;
            public string Descripcion { get; set; } = string.Empty;
            public int RecompensaOro { get; set; }
        }
}
