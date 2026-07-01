using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TAmigo
    {
        public int AmigoId { get; set; }

        public int UsuarioId { get; set; }

        public int UsuarioAmigoId { get; set; }

        public DateTime FechaAgregado { get; set; }

        public string EstadoAmistad { get; set; } = string.Empty;
    }
}
