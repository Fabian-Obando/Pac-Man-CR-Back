using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PartidasController : ControllerBase
    {
        private readonly VentasContext _context;

        public PartidasController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PartidaRespuestaDTO>>> ObtenerPartidas()
        {
            var partidas = await _context.Partidas
                .Select(partida => new PartidaRespuestaDTO
                {
                    PartidaId = partida.PartidaId,
                    SalaId = partida.SalaId,
                    MapaId = partida.MapaId,
                    DificultadId = partida.DificultadId,
                    FechaInicio = partida.FechaInicio,
                    FechaFin = partida.FechaFin,
                    EstadoPartida = partida.EstadoPartida,
                    GanadorId = partida.GanadorId
                })
                .ToListAsync();

            return Ok(partidas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PartidaRespuestaDTO>> ObtenerPartida(int id)
        {
            var partida = await _context.Partidas.FindAsync(id);

            if (partida == null)
            {
                return NotFound("Partida no encontrada.");
            }

            return Ok(ConvertirPartida(partida));
        }

        [HttpPost]
        public async Task<ActionResult<PartidaRespuestaDTO>> CrearPartida(PartidaCrearDTO request)
        {
            var salaExiste = await _context.Salas.AnyAsync(x => x.SalaId == request.SalaId);
            var mapaExiste = await _context.Mapas.AnyAsync(x => x.MapaId == request.MapaId);
            var dificultadExiste = await _context.Dificultades.AnyAsync(x => x.DificultadId == request.DificultadId);

            if (!salaExiste || !mapaExiste || !dificultadExiste)
            {
                return BadRequest("La sala, el mapa o la dificultad no existen.");
            }

            var partida = new Partida
            {
                SalaId = request.SalaId,
                MapaId = request.MapaId,
                DificultadId = request.DificultadId,
                FechaInicio = DateTime.Now,
                EstadoPartida = "EnCurso",
                GanadorId = null
            };

            _context.Partidas.Add(partida);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerPartida), new { id = partida.PartidaId }, ConvertirPartida(partida));
        }

        [HttpPut("{id}/finalizar")]
        public async Task<IActionResult> FinalizarPartida(int id, FinalizarPartidaDTO request)
        {
            var partida = await _context.Partidas.FindAsync(id);

            if (partida == null)
            {
                return NotFound("Partida no encontrada.");
            }

            if (request.GanadorId.HasValue)
            {
                var ganadorExiste = await _context.Usuarios.AnyAsync(x => x.UsuarioId == request.GanadorId.Value);
                if (!ganadorExiste)
                {
                    return BadRequest("El ganador indicado no existe.");
                }
            }

            partida.EstadoPartida = "Finalizada";
            partida.FechaFin = DateTime.Now;
            partida.GanadorId = request.GanadorId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static PartidaRespuestaDTO ConvertirPartida(Partida partida)
        {
            return new PartidaRespuestaDTO
            {
                PartidaId = partida.PartidaId,
                SalaId = partida.SalaId,
                MapaId = partida.MapaId,
                DificultadId = partida.DificultadId,
                FechaInicio = partida.FechaInicio,
                FechaFin = partida.FechaFin,
                EstadoPartida = partida.EstadoPartida,
                GanadorId = partida.GanadorId
            };
        }
    }
}
