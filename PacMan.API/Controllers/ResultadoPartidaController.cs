using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultadoPartidaController : ControllerBase
    {
        private readonly VentasContext _context;

        public ResultadoPartidaController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResultadoPartidumRespuestaDTO>>> Listar()
        {
            var datos = await _context.ResultadoPartida.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<ResultadoPartidumRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.ResultadoPartida.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoPartidumRespuestaDTO>> Crear(ResultadoPartidumCrearDTO request)
        {
            var entidad = new ResultadoPartidum
            {
                PartidaId = request.PartidaId,
                UsuarioId = request.UsuarioId,
                RolId = request.RolId,
                PosicionFinal = request.PosicionFinal,
                PuntosObtenidos = request.PuntosObtenidos,
                OroGanado = request.OroGanado,
                FechaRegistro = request.FechaRegistro,
            };

            _context.ResultadoPartida.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.ResultadoId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, ResultadoPartidumActualizarDTO request)
        {
            var entidad = await _context.ResultadoPartida.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.PartidaId = request.PartidaId;
            entidad.UsuarioId = request.UsuarioId;
            entidad.RolId = request.RolId;
            entidad.PosicionFinal = request.PosicionFinal;
            entidad.PuntosObtenidos = request.PuntosObtenidos;
            entidad.OroGanado = request.OroGanado;
            entidad.FechaRegistro = request.FechaRegistro;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.ResultadoPartida.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.ResultadoPartida.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static ResultadoPartidumRespuestaDTO ConvertirRespuesta(ResultadoPartidum entidad)
        {
            return new ResultadoPartidumRespuestaDTO
            {
                ResultadoId = entidad.ResultadoId,
                PartidaId = entidad.PartidaId,
                UsuarioId = entidad.UsuarioId,
                RolId = entidad.RolId,
                PosicionFinal = entidad.PosicionFinal,
                PuntosObtenidos = entidad.PuntosObtenidos,
                OroGanado = entidad.OroGanado,
                FechaRegistro = entidad.FechaRegistro,
            };
        }
    }
}
