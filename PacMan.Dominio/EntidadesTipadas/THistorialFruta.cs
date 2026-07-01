using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class THistorialFruta
    {
        public int HistorialFrutaId { get; set; }

        public int UsuarioId { get; set; }

        public int FrutaId { get; set; }

        public DateTime FechaConsumo { get; set; }
    }
}
