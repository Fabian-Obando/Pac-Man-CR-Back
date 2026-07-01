using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TLogro
    {
        public int LogroId { get; set; }

        public string NombreLogro { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public int RecompensaOro { get; set; }
    }
}
