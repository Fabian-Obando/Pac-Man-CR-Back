using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TPoderesActivo
    {
        public int PoderActivoId { get; set; }

        public int UsuarioId { get; set; }

        public int FrutaId { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public bool Activo { get; set; }
    }
}
