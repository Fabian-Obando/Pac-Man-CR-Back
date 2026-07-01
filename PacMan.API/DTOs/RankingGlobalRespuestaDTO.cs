namespace PacMan.API.DTOs
{
    public class RankingGlobalRespuestaDTO
        {
            public int RankingId { get; set; }
            public int UsuarioId { get; set; }
            public int Puntos { get; set; }
            public int? PosicionActual { get; set; }
            public DateTime FechaActualizacion { get; set; }
        }
}
