using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TUsuarioRecompensa
    {
        public int UsuarioRecompensaId { get; set; }

        public int UsuarioId { get; set; }

        public int RecompensaId { get; set; }

        public DateTime FechaObtencion { get; set; }
    }
}
