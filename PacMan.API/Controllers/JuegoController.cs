using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;
using System.Collections.Concurrent;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JuegoController : ControllerBase
    {

        private readonly VentasContext _context;

        public JuegoController(VentasContext context)
        {
            _context = context;
        }

        //=====================================================
        // MEMORIA DEL SERVIDOR
        //=====================================================

        private static readonly ConcurrentDictionary<int, EstadoPartidaServidor>
            PartidasActivas = new();

        //=====================================================
        // ESTADO DE UNA PARTIDA
        //=====================================================

        private class EstadoPartidaServidor
        {
            public int PartidaId { get; set; }

            public int SalaId { get; set; }

            public int MonedasRestantes { get; set; } = 200;

            public bool PartidaFinalizada { get; set; }

            public string EquipoGanador { get; set; } = "";

            public Dictionary<int, EstadoJugadorServidor> Jugadores
                = new();
        }

        //=====================================================
        // ESTADO DE CADA JUGADOR
        //=====================================================

        private class EstadoJugadorServidor
        {
            public int ParticipanteId { get; set; }

            public int UsuarioId { get; set; }

            public string NombreUsuario { get; set; } = "";

            public string Rol { get; set; } = "";

            public bool EsBot { get; set; }

            public int PosicionX { get; set; }

            public int PosicionY { get; set; }

            public string Direccion { get; set; } = "Derecha";

            public int Puntos { get; set; }

            public int Vidas { get; set; } = 3;

            public bool Vivo { get; set; } = true;
        }

        //=====================================================
        // OBTENER O CREAR EL ESTADO DEL SERVIDOR
        //=====================================================

        private async Task<EstadoPartidaServidor>
            ObtenerEstadoServidor(
            int partidaId)
        {

            if (PartidasActivas.TryGetValue(
                partidaId,
                out var estado))
            {
                return estado;
            }

            var partida = await _context.Partidas

                .Include(x => x.ParticipantesPartida)
                    .ThenInclude(x => x.Usuario)

                .Include(x => x.ParticipantesPartida)
                    .ThenInclude(x => x.Rol)

                .FirstOrDefaultAsync(x =>
                    x.PartidaId == partidaId);

            if (partida == null)
            {
                throw new Exception(
                    "La partida no existe.");
            }

            estado = new EstadoPartidaServidor
            {
                PartidaId = partida.PartidaId,
                SalaId = partida.SalaId,
                MonedasRestantes = 200,
                PartidaFinalizada = false
            };

            int posicionInicial = 2;

            foreach (var jugador in partida.ParticipantesPartida)
            {

                estado.Jugadores.Add(

                    jugador.ParticipanteId,

                    new EstadoJugadorServidor
                    {

                        ParticipanteId = jugador.ParticipanteId,

                        UsuarioId = jugador.UsuarioId ?? 0,

                        NombreUsuario =
                            jugador.EsBot
                                ? "BOT"
                                : jugador.Usuario!.NombreUsuario,

                        Rol = jugador.Rol.NombreRol,

                        EsBot = jugador.EsBot,

                        PosicionX = posicionInicial,

                        PosicionY = 2,

                        Direccion = "Derecha",

                        Puntos = jugador.PuntosPartida,

                        Vidas = 3,

                        Vivo = true

                    });

                posicionInicial += 3;

            }

            PartidasActivas.TryAdd(
                partidaId,
                estado);

            return estado;

        }
        //=====================================================
        // OBTENER JUEGO
        //=====================================================

        [HttpGet("{partidaId}")]
        public async Task<ActionResult<JuegoRespuestaDTO>>
        ObtenerJuego(
            int partidaId)
        {

            var partida = await _context.Partidas

                .Include(x => x.ParticipantesPartida)
                    .ThenInclude(x => x.Usuario)

                .Include(x => x.ParticipantesPartida)
                    .ThenInclude(x => x.Rol)

                .FirstOrDefaultAsync(x =>
                    x.PartidaId == partidaId);

            if (partida == null)
                return NotFound("La partida no existe.");

            var estado =
                await ObtenerEstadoServidor(partidaId);

            var respuesta = new JuegoRespuestaDTO
            {

                PartidaId = partida.PartidaId,

                SalaId = partida.SalaId,

                EstadoPartida = partida.EstadoPartida,

                MonedasRestantes =
                    estado.MonedasRestantes,

                PartidaFinalizada =
                    estado.PartidaFinalizada,

                Jugadores =
                    estado.Jugadores.Values

                        .Select(j => new JugadorJuegoDTO
                        {

                            ParticipanteId =
                                j.ParticipanteId,

                            UsuarioId =
                                j.UsuarioId,

                            NombreUsuario =
                                j.NombreUsuario,

                            NombreRol =
                                j.Rol,

                            EsBot =
                                j.EsBot,

                            PosicionX =
                                j.PosicionX,

                            PosicionY =
                                j.PosicionY,

                            Puntos =
                                j.Puntos,

                            Vivo =
                                j.Vivo

                        })

                        .ToList()

            };

            return Ok(respuesta);

        }
        //=====================================================
        // MOVER JUGADOR
        //=====================================================

        [HttpPost("{partidaId}/Mover")]
        public async Task<ActionResult<JuegoRespuestaDTO>>
        MoverJugador(
            int partidaId,
            MoverJugadorDTO request)
        {

            var estado =
                await ObtenerEstadoServidor(partidaId);

            var jugador = estado.Jugadores.Values

                .FirstOrDefault(x =>
                    x.UsuarioId == request.UsuarioId);

            if (jugador == null)
                return NotFound("Jugador no encontrado.");

            jugador.PosicionX =
                request.PosicionX;

            jugador.PosicionY =
                request.PosicionY;

            jugador.Direccion =
                request.Direccion;

            return await ObtenerJuego(partidaId);

        }
        //=====================================================
        // ACTUALIZAR ESTADO
        //=====================================================

        [HttpPost("{partidaId}/ActualizarEstado")]
        public async Task<ActionResult<JuegoRespuestaDTO>>
        ActualizarEstado(
            int partidaId,
            MoverJugadorDTO request)
        {

            return await MoverJugador(
                partidaId,
                request);

        }
        //=====================================================
        // ESTADO DEL JUEGO
        //=====================================================

        [HttpGet("{partidaId}/Estado")]
        public async Task<ActionResult<JuegoRespuestaDTO>>
        EstadoJuego(
            int partidaId)
        {

            return await ObtenerJuego(partidaId);

        }
        //=====================================================
        // FINALIZAR PARTIDA
        //=====================================================

        [HttpPost("{partidaId}/Finalizar")]
        public async Task<ActionResult<JuegoRespuestaDTO>>
        FinalizarPartida(
            int partidaId,
            FinalizarJuegoDTO request)
        {

            var partida = await _context.Partidas

                .Include(x => x.ParticipantesPartida)

                .FirstOrDefaultAsync(x =>
                    x.PartidaId == partidaId);

            if (partida == null)
                return NotFound("La partida no existe.");

            var sala = await _context.Salas
                .FirstAsync(x =>
                    x.SalaId == partida.SalaId);

            var estado =
                await ObtenerEstadoServidor(partidaId);

            partida.EstadoPartida = "Finalizada";

            partida.FechaFin = DateTime.Now;

            sala.EstadoSala = "Finalizada";

            estado.PartidaFinalizada = true;

            await GuardarResultados(
                partida,
                estado);

            await ActualizarRanking(
                partida);

            PartidasActivas.TryRemove(
                partidaId,
                out _);

            await _context.SaveChangesAsync();

            return await ObtenerJuego(partidaId);

        }
        //=====================================================
        // GUARDAR RESULTADOS
        //=====================================================

        private async Task GuardarResultados(

            Partida partida,

            EstadoPartidaServidor estado)

        {

            int posicion = 1;

            foreach (var jugador in estado.Jugadores.Values

                .OrderByDescending(x => x.Puntos))

            {

                if (jugador.EsBot)
                    continue;

                var rol = await _context.RolesJuegos

                    .FirstAsync(x =>
                        x.NombreRol == jugador.Rol);

                _context.ResultadoPartida.Add(

                    new ResultadoPartidum
                    {

                        PartidaId = partida.PartidaId,

                        UsuarioId = jugador.UsuarioId,

                        RolId = rol.RolId,

                        PosicionFinal = posicion,

                        PuntosObtenidos = jugador.Puntos,

                        OroGanado = jugador.Puntos / 10,

                        FechaRegistro = DateTime.Now

                    });

                posicion++;

            }

        }
        //=====================================================
        // ACTUALIZAR RANKING
        //=====================================================

        private async Task ActualizarRanking(

            Partida partida)

        {

            var resultados = await _context.ResultadoPartida

                .Where(x =>
                    x.PartidaId == partida.PartidaId)

                .ToListAsync();

            foreach (var resultado in resultados)
            {

                var ranking = await _context.RankingGlobals

                    .FirstOrDefaultAsync(x =>
                        x.UsuarioId == resultado.UsuarioId);

                if (ranking == null)
                {

                    ranking = new RankingGlobal
                    {

                        UsuarioId = resultado.UsuarioId,

                        Puntos = resultado.PuntosObtenidos,

                        FechaActualizacion = DateTime.Now

                    };

                    _context.RankingGlobals.Add(
                        ranking);

                }
                else
                {

                    ranking.Puntos +=
                        resultado.PuntosObtenidos;

                    ranking.FechaActualizacion =
                        DateTime.Now;

                }

            }

        }
        //=====================================================
        // OBTENER GANADOR
        //=====================================================

        private string ObtenerEquipoGanador(

            EstadoPartidaServidor estado)

        {

            int pacman = estado.Jugadores.Values

                .Where(x => x.Rol == "Pac-Man")

                .Sum(x => x.Puntos);

            int malos = estado.Jugadores.Values

                .Where(x =>
                    x.Rol == "Fantasma" ||
                    x.Rol == "Monstruo")

                .Sum(x => x.Puntos);

            if (pacman >= malos)
                return "Pac-Man";

            return "Fantasma";
        }
    }
}