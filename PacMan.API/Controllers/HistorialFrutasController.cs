using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistorialFrutasController : ControllerBase
    {
        private readonly VentasContext _context;

        public HistorialFrutasController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistorialFrutaRespuestaDTO>>> Listar()
        {
            var datos = await _context.HistorialFrutas.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<HistorialFrutaRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.HistorialFrutas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<HistorialFrutaRespuestaDTO>> Crear(HistorialFrutaCrearDTO request)
        {
            var entidad = new HistorialFruta
            {
                UsuarioId = request.UsuarioId,
                FrutaId = request.FrutaId,
                FechaConsumo = request.FechaConsumo,
            };

            _context.HistorialFrutas.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.HistorialFrutaId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, HistorialFrutaActualizarDTO request)
        {
            var entidad = await _context.HistorialFrutas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.FrutaId = request.FrutaId;
            entidad.FechaConsumo = request.FechaConsumo;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.HistorialFrutas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.HistorialFrutas.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static HistorialFrutaRespuestaDTO ConvertirRespuesta(HistorialFruta entidad)
        {
            return new HistorialFrutaRespuestaDTO
            {
                HistorialFrutaId = entidad.HistorialFrutaId,
                UsuarioId = entidad.UsuarioId,
                FrutaId = entidad.FrutaId,
                FechaConsumo = entidad.FechaConsumo,
            };
        }
    }
}
