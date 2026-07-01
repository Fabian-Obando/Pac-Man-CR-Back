using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioRecompensasController : ControllerBase
    {
        private readonly VentasContext _context;

        public UsuarioRecompensasController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioRecompensaRespuestaDTO>>> Listar()
        {
            var datos = await _context.UsuarioRecompensas.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<UsuarioRecompensaRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.UsuarioRecompensas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioRecompensaRespuestaDTO>> Crear(UsuarioRecompensaCrearDTO request)
        {
            var entidad = new UsuarioRecompensa
            {
                UsuarioId = request.UsuarioId,
                RecompensaId = request.RecompensaId,
                FechaObtencion = request.FechaObtencion,
            };

            _context.UsuarioRecompensas.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.UsuarioRecompensaId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, UsuarioRecompensaActualizarDTO request)
        {
            var entidad = await _context.UsuarioRecompensas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.RecompensaId = request.RecompensaId;
            entidad.FechaObtencion = request.FechaObtencion;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.UsuarioRecompensas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.UsuarioRecompensas.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static UsuarioRecompensaRespuestaDTO ConvertirRespuesta(UsuarioRecompensa entidad)
        {
            return new UsuarioRecompensaRespuestaDTO
            {
                UsuarioRecompensaId = entidad.UsuarioRecompensaId,
                UsuarioId = entidad.UsuarioId,
                RecompensaId = entidad.RecompensaId,
                FechaObtencion = entidad.FechaObtencion,
            };
        }
    }
}
