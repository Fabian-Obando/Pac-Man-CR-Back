namespace PacMan.API.DTOs
{
    public class FrutasEspecialeCrearDTO
        {
            public string NombreFruta { get; set; } = string.Empty;
            public string TipoEfecto { get; set; } = string.Empty;
            public int ValorEfecto { get; set; }
            public int DuracionSegundos { get; set; }
        }
}
