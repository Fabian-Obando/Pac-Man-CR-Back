using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RankingGlobalsController : ControllerBase
    {
        private readonly VentasContext _context;

        public RankingGlobalsController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RankingGlobalRespuestaDTO>>> Listar()
        {
            var datos = await _context.RankingGlobals.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<RankingGlobalRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.RankingGlobals.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<RankingGlobalRespuestaDTO>> Crear(RankingGlobalCrearDTO request)
        {
            var entidad = new RankingGlobal
            {
                UsuarioId = request.UsuarioId,
                Puntos = request.Puntos,
                PosicionActual = request.PosicionActual,
                FechaActualizacion = request.FechaActualizacion,
            };

            _context.RankingGlobals.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.RankingId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, RankingGlobalActualizarDTO request)
        {
            var entidad = await _context.RankingGlobals.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.Puntos = request.Puntos;
            entidad.PosicionActual = request.PosicionActual;
            entidad.FechaActualizacion = request.FechaActualizacion;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.RankingGlobals.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.RankingGlobals.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static RankingGlobalRespuestaDTO ConvertirRespuesta(RankingGlobal entidad)
        {
            return new RankingGlobalRespuestaDTO
            {
                RankingId = entidad.RankingId,
                UsuarioId = entidad.UsuarioId,
                Puntos = entidad.Puntos,
                PosicionActual = entidad.PosicionActual,
                FechaActualizacion = entidad.FechaActualizacion,
            };
        }
    }
}
