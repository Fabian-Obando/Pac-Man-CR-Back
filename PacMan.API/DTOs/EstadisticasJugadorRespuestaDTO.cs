namespace PacMan.API.DTOs
{
    public class EstadisticasJugadorRespuestaDTO
        {
            public int EstadisticaId { get; set; }
            public int UsuarioId { get; set; }
            public int PartidasJugadas { get; set; }
            public int PartidasGanadas { get; set; }
            public int PartidasPerdidas { get; set; }
            public int FrutasConsumidas { get; set; }
            public int OroGanado { get; set; }
        }
}
