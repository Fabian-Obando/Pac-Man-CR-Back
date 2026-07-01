namespace PacMan.API.DTOs
{
    public class FrutasEspecialeActualizarDTO
        {
            public string NombreFruta { get; set; } = string.Empty;
            public string TipoEfecto { get; set; } = string.Empty;
            public int ValorEfecto { get; set; }
            public int DuracionSegundos { get; set; }
        }
}
