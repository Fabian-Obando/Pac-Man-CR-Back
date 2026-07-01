using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipantesPartidaController : ControllerBase
    {
        private readonly VentasContext _context;

        public ParticipantesPartidaController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ParticipantesPartidumRespuestaDTO>>> Listar()
        {
            var datos = await _context.ParticipantesPartida.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<ParticipantesPartidumRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.ParticipantesPartida.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<ParticipantesPartidumRespuestaDTO>> Crear(ParticipantesPartidumCrearDTO request)
        {
            var entidad = new ParticipantesPartidum
            {
                PartidaId = request.PartidaId,
                UsuarioId = request.UsuarioId,
                RolId = request.RolId,
                EsBot = request.EsBot,
                PuntosPartida = request.PuntosPartida,
                EstadoJugador = request.EstadoJugador,
            };

            _context.ParticipantesPartida.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.ParticipanteId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, ParticipantesPartidumActualizarDTO request)
        {
            var entidad = await _context.ParticipantesPartida.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.PartidaId = request.PartidaId;
            entidad.UsuarioId = request.UsuarioId;
            entidad.RolId = request.RolId;
            entidad.EsBot = request.EsBot;
            entidad.PuntosPartida = request.PuntosPartida;
            entidad.EstadoJugador = request.EstadoJugador;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.ParticipantesPartida.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.ParticipantesPartida.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static ParticipantesPartidumRespuestaDTO ConvertirRespuesta(ParticipantesPartidum entidad)
        {
            return new ParticipantesPartidumRespuestaDTO
            {
                ParticipanteId = entidad.ParticipanteId,
                PartidaId = entidad.PartidaId,
                UsuarioId = entidad.UsuarioId,
                RolId = entidad.RolId,
                EsBot = entidad.EsBot,
                PuntosPartida = entidad.PuntosPartida,
                EstadoJugador = entidad.EstadoJugador,
            };
        }
    }
}
