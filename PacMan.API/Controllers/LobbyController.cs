using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public partial class LobbyController : ControllerBase
    {

        private readonly VentasContext _context;

        public LobbyController(VentasContext context)
        {
            _context = context;
        }

        //==================================================
        // OBTENER LOBBY
        //==================================================

        [HttpGet("{salaId}")]
        public async Task<ActionResult<LobbyRespuestaDTO>> ObtenerLobby(int salaId)
        {

            var sala = await _context.Salas
                .Include(x => x.Partida)
                .FirstOrDefaultAsync(x => x.SalaId == salaId);

            if (sala == null)
                return NotFound("Sala no encontrada.");

            var partida = await _context.Partidas

                .Include(x => x.Mapa)

                .Include(x => x.Dificultad)

                .Include(x => x.ParticipantesPartida)

                    .ThenInclude(x => x.Usuario)

                .Include(x => x.ParticipantesPartida)

                    .ThenInclude(x => x.Rol)

                .FirstOrDefaultAsync(x =>

                    x.SalaId == salaId &&
                    x.EstadoPartida == "Pendiente");

            if (partida == null)
            {
                return Ok(new LobbyRespuestaDTO
                {
                    SalaId = sala.SalaId,
                    CodigoSala = sala.CodigoSala,
                    JugadorCreadorId = sala.JugadorCreadorId,
                    EstadoSala = sala.EstadoSala,
                    JugadoresActuales = sala.JugadoresActuales,
                    MaxJugadores = sala.MaxJugadores,
                    Jugadores = new List<JugadorLobbyRespuestaDTO>()
                });
            }

            var respuesta = new LobbyRespuestaDTO
            {

                SalaId = sala.SalaId,

                PartidaId = partida.PartidaId,

                CodigoSala = sala.CodigoSala,

                JugadorCreadorId = sala.JugadorCreadorId,

                EstadoSala = sala.EstadoSala,

                EstadoPartida = partida.EstadoPartida,

                JugadoresActuales = sala.JugadoresActuales,

                MaxJugadores = sala.MaxJugadores,

                MapaId = partida.MapaId,

                NombreMapa = partida.Mapa.NombreMapa,

                DificultadId = partida.DificultadId,

                NombreDificultad = partida.Dificultad.NombreDificultad,

                TodosListos = partida.ParticipantesPartida
                    .All(x => x.EstadoJugador == "Listo"),

                Jugadores = partida.ParticipantesPartida

                    .OrderBy(x => x.ParticipanteId)

                    .Select(x => new JugadorLobbyRespuestaDTO
                    {

                        ParticipanteId = x.ParticipanteId,

                        UsuarioId = x.UsuarioId,

                        NombreUsuario =

                            x.EsBot
                            ? "BOT"
                            : x.Usuario!.NombreUsuario,

                        RolId = x.RolId,

                        NombreRol = x.Rol.NombreRol,

                        EsBot = x.EsBot,

                        EstadoJugador = x.EstadoJugador,

                        PuntosPartida = x.PuntosPartida,

                        EsCreador =
                            x.UsuarioId == sala.JugadorCreadorId

                    }).ToList()

            };

            return Ok(respuesta);

        }

        //==================================================
        // INICIALIZAR LOBBY
        //==================================================

        [HttpPost("{salaId}/Inicializar")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            InicializarLobby(
            int salaId,
            LobbyInicializarDTO request)
        {

            var sala = await _context.Salas
                .FirstOrDefaultAsync(x => x.SalaId == salaId);

            if (sala == null)
                return NotFound("Sala no encontrada.");

            var existe = await _context.Partidas.AnyAsync(x =>
                x.SalaId == salaId &&
                x.EstadoPartida == "Pendiente");

            if (existe)
                return BadRequest("El lobby ya fue creado.");

            var partida = new Partida
            {

                SalaId = sala.SalaId,

                MapaId = request.MapaId ?? 1,

                DificultadId = request.DificultadId ?? 1,

                EstadoPartida = "Pendiente"

            };

            _context.Partidas.Add(partida);

            await _context.SaveChangesAsync();

            var participante = new ParticipantesPartidum
            {

                PartidaId = partida.PartidaId,

                UsuarioId = request.UsuarioId,

                RolId = 1,

                EstadoJugador = "Seleccionando",

                EsBot = false,

                PuntosPartida = 0

            };

            _context.ParticipantesPartida.Add(participante);

            sala.JugadoresActuales = 1;

            await _context.SaveChangesAsync();

            return await ObtenerLobby(salaId);

        }

        //==================================================
        // UNIRSE AL LOBBY
        //==================================================

        [HttpPost("{salaId}/Unirse")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            UnirseLobby(
            int salaId,
            LobbyUnirseDTO request)
        {

            var sala = await _context.Salas
                .FirstOrDefaultAsync(x => x.SalaId == salaId);

            if (sala == null)
                return NotFound("Sala no encontrada.");

            var partida = await _context.Partidas
                .FirstOrDefaultAsync(x =>
                    x.SalaId == salaId &&
                    x.EstadoPartida == "Pendiente");

            if (partida == null)
                return BadRequest("El lobby no existe.");

            if (sala.JugadoresActuales >= sala.MaxJugadores)
                return BadRequest("La sala está llena.");

            bool yaExiste = await _context.ParticipantesPartida.AnyAsync(x =>
                x.PartidaId == partida.PartidaId &&
                x.UsuarioId == request.UsuarioId);

            if (yaExiste)
                return await ObtenerLobby(salaId);

            var participante = new ParticipantesPartidum
            {

                PartidaId = partida.PartidaId,

                UsuarioId = request.UsuarioId,

                RolId = 1,

                EstadoJugador = "Seleccionando",

                EsBot = false,

                PuntosPartida = 0

            };

            _context.ParticipantesPartida.Add(participante);

            sala.JugadoresActuales++;

            await _context.SaveChangesAsync();

            return await ObtenerLobby(salaId);

        }

        //==================================================
        // AGREGAR BOT
        //==================================================

        [HttpPost("{salaId}/AgregarBot")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            AgregarBot(
            int salaId,
            LobbyAgregarBotDTO request)
        {

            var sala = await _context.Salas
                .FirstOrDefaultAsync(x => x.SalaId == salaId);

            if (sala == null)
                return NotFound("Sala no encontrada.");

            if (sala.JugadorCreadorId != request.UsuarioCreadorId)
                return BadRequest("Solo el creador puede agregar bots.");

            if (sala.JugadoresActuales >= sala.MaxJugadores)
                return BadRequest("La sala está llena.");

            var partida = await _context.Partidas
                .Include(x => x.ParticipantesPartida)
                .FirstOrDefaultAsync(x =>
                    x.SalaId == salaId &&
                    x.EstadoPartida == "Pendiente");

            if (partida == null)
                return BadRequest("No existe un lobby.");

            int pacman =
                partida.ParticipantesPartida.Count(x => x.RolId == 1);

            int fantasma =
                partida.ParticipantesPartida.Count(x => x.RolId == 2);

            int monstruo =
                partida.ParticipantesPartida.Count(x => x.RolId == 3);

            int rolDisponible;

            if (pacman < 2)
                rolDisponible = 1;
            else if (fantasma < 1)
                rolDisponible = 2;
            else if (monstruo < 1)
                rolDisponible = 3;
            else
                return BadRequest("Todos los roles ya fueron ocupados.");

            var bot = new ParticipantesPartidum
            {
                PartidaId = partida.PartidaId,
                UsuarioId = null,
                RolId = rolDisponible,
                EsBot = true,
                EstadoJugador = "Listo",
                PuntosPartida = 0
            };

            _context.ParticipantesPartida.Add(bot);

            sala.JugadoresActuales++;

            await _context.SaveChangesAsync();

            return await ObtenerLobby(salaId);

        }

        //==================================================
        // CAMBIAR ROL
        //==================================================
        [HttpPut("{salaId}/Rol")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            CambiarRol(
            int salaId,
            LobbyCambiarRolDTO request)
        {

            var partida = await _context.Partidas
                .Include(x => x.ParticipantesPartida)
                .FirstOrDefaultAsync(x =>
                    x.SalaId == salaId &&
                    x.EstadoPartida == "Pendiente");

            if (partida == null)
                return BadRequest("No existe el lobby.");

            var jugador = partida.ParticipantesPartida
                .FirstOrDefault(x =>
                    x.UsuarioId == request.UsuarioId);

            if (jugador == null)
                return NotFound("Jugador no encontrado.");

            if (jugador.RolId != request.RolId)
            {

                int cantidad = partida.ParticipantesPartida
                    .Count(x => x.RolId == request.RolId);

                if (request.RolId == 1 && cantidad >= 2)
                    return BadRequest("Ya existen dos Pac-Man.");

                if (request.RolId == 2 && cantidad >= 1)
                    return BadRequest("Ya existe un Fantasma.");

                if (request.RolId == 3 && cantidad >= 1)
                    return BadRequest("Ya existe un Monstruo.");

            }

            jugador.RolId = request.RolId;

            await _context.SaveChangesAsync();

            return await ObtenerLobby(salaId);

        }

        //==================================================
        // CAMBIAR ESTADO
        //==================================================

        [HttpPut("{salaId}/Estado")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            CambiarEstado(
            int salaId,
            LobbyCambiarEstadoDTO request)
        {

            var partida = await _context.Partidas
                .FirstOrDefaultAsync(x =>
                    x.SalaId == salaId &&
                    x.EstadoPartida == "Pendiente");

            if (partida == null)
                return BadRequest();

            var jugador = await _context.ParticipantesPartida
                .FirstOrDefaultAsync(x =>
                    x.PartidaId == partida.PartidaId &&
                    x.UsuarioId == request.UsuarioId);

            if (jugador == null)
                return NotFound();

            jugador.EstadoJugador = request.EstadoJugador;

            await _context.SaveChangesAsync();

            return await ObtenerLobby(salaId);

        }
        //==================================================
        // INICIAR PARTIDA
        //==================================================

        [HttpPost("{salaId}/Iniciar")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
      IniciarPartida(
      int salaId,
      LobbyIniciarPartidaDTO request)
        {

            var sala = await _context.Salas
                .FirstOrDefaultAsync(x => x.SalaId == salaId);

            if (sala == null)
                return NotFound("Sala no encontrada.");

            if (sala.JugadorCreadorId != request.UsuarioCreadorId)
                return BadRequest("Solo el creador puede iniciar.");

            var partida = await _context.Partidas

                .Include(x => x.ParticipantesPartida)

                .FirstOrDefaultAsync(x =>

                    x.SalaId == salaId &&
                    x.EstadoPartida == "Pendiente");

            if (partida == null)
                return BadRequest("No existe un lobby.");

            if (partida.ParticipantesPartida.Count != 4)
                return BadRequest("Se requieren 4 participantes.");

            int pacman =
                partida.ParticipantesPartida.Count(x => x.RolId == 1);

            int fantasma =
                partida.ParticipantesPartida.Count(x => x.RolId == 2);

            int monstruo =
                partida.ParticipantesPartida.Count(x => x.RolId == 3);

            if (pacman != 2)
                return BadRequest("Debe haber exactamente 2 Pac-Man.");

            if (fantasma != 1)
                return BadRequest("Debe haber exactamente 1 Fantasma.");

            if (monstruo != 1)
                return BadRequest("Debe haber exactamente 1 Monstruo.");

            bool todosListos =
                partida.ParticipantesPartida
                    .All(x => x.EstadoJugador == "Listo");

            if (!todosListos)
                return BadRequest("Todos deben estar listos.");

            partida.EstadoPartida = "Jugando";

            partida.FechaInicio = DateTime.Now;

            sala.EstadoSala = "Jugando";

            await _context.SaveChangesAsync();

            return await ObtenerLobby(salaId);

        }

        //==================================================
        // SALIR DEL LOBBY
        //==================================================

        [HttpDelete("{salaId}/Salir/{usuarioId}")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
           SalirLobby(
           int salaId,
           int usuarioId)
        {

            var sala = await _context.Salas
                .FirstOrDefaultAsync(x => x.SalaId == salaId);

            if (sala == null)
                return NotFound();

            var partida = await _context.Partidas

                .Include(x => x.ParticipantesPartida)

                .FirstOrDefaultAsync(x =>

                    x.SalaId == salaId &&
                    (x.EstadoPartida == "Pendiente" ||
                     x.EstadoPartida == "Jugando"));

            if (partida == null)
                return BadRequest();

            var participante =
                partida.ParticipantesPartida
                    .FirstOrDefault(x =>
                        x.UsuarioId == usuarioId);

            if (participante != null)
            {
                _context.ParticipantesPartida.Remove(participante);

                sala.JugadoresActuales--;

                if (sala.JugadoresActuales < 0)
                    sala.JugadoresActuales = 0;
            }

            /*
             * Si sale el creador,
             * cerramos completamente la sala.
             */
            if (usuarioId == sala.JugadorCreadorId)
            {

                _context.ParticipantesPartida.RemoveRange(
                    partida.ParticipantesPartida);

                sala.JugadoresActuales = 0;

                sala.EstadoSala = "Cerrada";

                partida.EstadoPartida = "Cancelada";

            }

            await _context.SaveChangesAsync();

            return Ok();

        }
    }
}