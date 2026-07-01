namespace PacMan.API.DTOs
{
    public class ListaEsperaRespuestaDTO
        {
            public int EsperaId { get; set; }
            public int UsuarioId { get; set; }
            public DateTime FechaIngreso { get; set; }
            public string EstadoEspera { get; set; } = string.Empty;
        }
}
