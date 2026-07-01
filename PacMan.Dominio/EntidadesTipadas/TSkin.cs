using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TSkin
    {
        public int SkinId { get; set; }

        public string NombreSkin { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public string TipoPersonaje { get; set; } = string.Empty;

        public int PrecioOro { get; set; }

        public bool Activa { get; set; }
    }
}
