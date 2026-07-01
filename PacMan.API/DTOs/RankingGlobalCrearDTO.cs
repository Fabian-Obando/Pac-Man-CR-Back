namespace PacMan.API.DTOs
{
    public class RankingGlobalCrearDTO
        {
            public int UsuarioId { get; set; }
            public int Puntos { get; set; }
            public int? PosicionActual { get; set; }
            public DateTime FechaActualizacion { get; set; }
        }
}
