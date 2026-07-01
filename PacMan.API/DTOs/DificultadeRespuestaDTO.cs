namespace PacMan.API.DTOs
{
    public class DificultadeRespuestaDTO
        {
            public int DificultadId { get; set; }
            public string NombreDificultad { get; set; } = string.Empty;
            public decimal MultiplicadorOro { get; set; }
            public int VelocidadBots { get; set; }
        }
}
