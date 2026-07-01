using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TDificultade
    {
        public int DificultadId { get; set; }

        public string NombreDificultad { get; set; } = string.Empty;

        public decimal MultiplicadorOro { get; set; }

        public int VelocidadBots { get; set; }
    }
}
