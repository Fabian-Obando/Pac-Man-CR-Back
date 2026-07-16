namespace PacMan.API.DTOs
{
    public class LobbyInicializarDTO
    {
        public int UsuarioId { get; set; }

        public int? MapaId { get; set; }

        public int? DificultadId { get; set; }
    }
}