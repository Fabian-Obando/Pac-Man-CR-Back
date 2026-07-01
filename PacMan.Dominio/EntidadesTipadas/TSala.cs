using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TSala
    {
        public int SalaId { get; set; }

        public string CodigoSala { get; set; } = string.Empty;

        public int JugadorCreadorId { get; set; }

        public string EstadoSala { get; set; } = string.Empty;

        public int JugadoresActuales { get; set; }

        public int MaxJugadores { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
