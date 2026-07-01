using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TRankingGlobal
    {
        public int RankingId { get; set; }

        public int UsuarioId { get; set; }

        public int Puntos { get; set; }

        public int? PosicionActual { get; set; }

        public DateTime FechaActualizacion { get; set; }
    }
}
