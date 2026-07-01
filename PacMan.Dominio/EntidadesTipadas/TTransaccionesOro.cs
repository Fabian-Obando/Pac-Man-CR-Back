using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TTransaccionesOro
    {
        public int TransaccionId { get; set; }

        public int UsuarioId { get; set; }

        public int Cantidad { get; set; }

        public string TipoMovimiento { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public DateTime FechaMovimiento { get; set; }
    }
}
