namespace PacMan.API.DTOs
{
    public class UsuarioLogroCrearDTO
        {
            public int UsuarioId { get; set; }
            public int LogroId { get; set; }
            public DateTime FechaDesbloqueo { get; set; }
        }
}
