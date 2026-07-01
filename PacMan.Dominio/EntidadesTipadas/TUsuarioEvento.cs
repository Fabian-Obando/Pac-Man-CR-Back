using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TUsuarioEvento
    {
        public int UsuarioEventoId { get; set; }

        public int UsuarioId { get; set; }

        public int EventoId { get; set; }

        public DateTime FechaParticipacion { get; set; }

        public bool RecompensaReclamada { get; set; }
    }
}
