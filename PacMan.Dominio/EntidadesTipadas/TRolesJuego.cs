using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TRolesJuego
    {
        public int RolId { get; set; }

        public string NombreRol { get; set; } = string.Empty;

        public string? Descripcion { get; set; }
    }
}
