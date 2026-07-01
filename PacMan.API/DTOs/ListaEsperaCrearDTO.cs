namespace PacMan.API.DTOs
{
    public class ListaEsperaCrearDTO
        {
            public int UsuarioId { get; set; }
            public DateTime FechaIngreso { get; set; }
            public string EstadoEspera { get; set; } = string.Empty;
        }
}
