namespace PacMan.API.DTOs
{
    public class ListaEsperaRespuestaDTO
    {
        public int EsperaId { get; set; }

        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public int Nivel { get; set; }

        public DateTime FechaIngreso { get; set; }

        public string EstadoEspera { get; set; } = string.Empty;

        public int Posicion { get; set; }
    }
}