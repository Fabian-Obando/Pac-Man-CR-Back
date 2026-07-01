using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventosJuegosController : ControllerBase
    {
        private readonly VentasContext _context;

        public EventosJuegosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventosJuegoRespuestaDTO>>> Listar()
        {
            var datos = await _context.EventosJuegos.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<EventosJuegoRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.EventosJuegos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<EventosJuegoRespuestaDTO>> Crear(EventosJuegoCrearDTO request)
        {
            var entidad = new EventosJuego
            {
                NombreEvento = request.NombreEvento,
                Descripcion = request.Descripcion,
                FechaInicio = request.FechaInicio,
                FechaFin = request.FechaFin,
                MultiplicadorOro = request.MultiplicadorOro,
                Activo = request.Activo,
            };

            _context.EventosJuegos.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.EventoId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, EventosJuegoActualizarDTO request)
        {
            var entidad = await _context.EventosJuegos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.NombreEvento = request.NombreEvento;
            entidad.Descripcion = request.Descripcion;
            entidad.FechaInicio = request.FechaInicio;
            entidad.FechaFin = request.FechaFin;
            entidad.MultiplicadorOro = request.MultiplicadorOro;
            entidad.Activo = request.Activo;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.EventosJuegos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.EventosJuegos.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static EventosJuegoRespuestaDTO ConvertirRespuesta(EventosJuego entidad)
        {
            return new EventosJuegoRespuestaDTO
            {
                EventoId = entidad.EventoId,
                NombreEvento = entidad.NombreEvento,
                Descripcion = entidad.Descripcion,
                FechaInicio = entidad.FechaInicio,
                FechaFin = entidad.FechaFin,
                MultiplicadorOro = entidad.MultiplicadorOro,
                Activo = entidad.Activo,
            };
        }
    }
}
