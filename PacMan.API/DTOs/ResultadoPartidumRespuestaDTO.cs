namespace PacMan.API.DTOs
{
    public class ResultadoPartidumRespuestaDTO
        {
            public int ResultadoId { get; set; }
            public int PartidaId { get; set; }
            public int UsuarioId { get; set; }
            public int RolId { get; set; }
            public int PosicionFinal { get; set; }
            public int PuntosObtenidos { get; set; }
            public int OroGanado { get; set; }
            public DateTime FechaRegistro { get; set; }
        }
}
