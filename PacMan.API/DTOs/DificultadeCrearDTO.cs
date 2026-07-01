namespace PacMan.API.DTOs
{
    public class DificultadeCrearDTO
        {
            public string NombreDificultad { get; set; } = string.Empty;
            public decimal MultiplicadorOro { get; set; }
            public int VelocidadBots { get; set; }
        }
}
