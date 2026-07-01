namespace PacMan.API.DTOs
{
    public class DificultadeActualizarDTO
        {
            public string NombreDificultad { get; set; } = string.Empty;
            public decimal MultiplicadorOro { get; set; }
            public int VelocidadBots { get; set; }
        }
}
