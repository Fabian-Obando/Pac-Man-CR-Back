using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TUsuarioLogro
    {
        public int UsuarioLogroId { get; set; }

        public int UsuarioId { get; set; }

        public int LogroId { get; set; }

        public DateTime FechaDesbloqueo { get; set; }
    }
}
