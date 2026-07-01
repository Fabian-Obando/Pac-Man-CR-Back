namespace PacMan.API.DTOs
{
    public class PoderesActivoCrearDTO
        {
            public int UsuarioId { get; set; }
            public int FrutaId { get; set; }
            public DateTime FechaInicio { get; set; }
            public DateTime FechaFin { get; set; }
            public bool Activo { get; set; }
        }
}
