using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioEventosController : ControllerBase
    {
        private readonly VentasContext _context;

        public UsuarioEventosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioEventoRespuestaDTO>>> Listar()
        {
            var datos = await _context.UsuarioEventos.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<UsuarioEventoRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.UsuarioEventos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioEventoRespuestaDTO>> Crear(UsuarioEventoCrearDTO request)
        {
            var entidad = new UsuarioEvento
            {
                UsuarioId = request.UsuarioId,
                EventoId = request.EventoId,
                FechaParticipacion = request.FechaParticipacion,
                RecompensaReclamada = request.RecompensaReclamada,
            };

            _context.UsuarioEventos.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.UsuarioEventoId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, UsuarioEventoActualizarDTO request)
        {
            var entidad = await _context.UsuarioEventos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.EventoId = request.EventoId;
            entidad.FechaParticipacion = request.FechaParticipacion;
            entidad.RecompensaReclamada = request.RecompensaReclamada;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.UsuarioEventos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.UsuarioEventos.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static UsuarioEventoRespuestaDTO ConvertirRespuesta(UsuarioEvento entidad)
        {
            return new UsuarioEventoRespuestaDTO
            {
                UsuarioEventoId = entidad.UsuarioEventoId,
                UsuarioId = entidad.UsuarioId,
                EventoId = entidad.EventoId,
                FechaParticipacion = entidad.FechaParticipacion,
                RecompensaReclamada = entidad.RecompensaReclamada,
            };
        }
    }
}
