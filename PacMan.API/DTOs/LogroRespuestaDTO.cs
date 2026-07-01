namespace PacMan.API.DTOs
{
    public class LogroRespuestaDTO
        {
            public int LogroId { get; set; }
            public string NombreLogro { get; set; } = string.Empty;
            public string Descripcion { get; set; } = string.Empty;
            public int RecompensaOro { get; set; }
        }
}
