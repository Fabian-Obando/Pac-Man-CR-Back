using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificacionesController : ControllerBase
    {
        private readonly VentasContext _context;

        public NotificacionesController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificacioneRespuestaDTO>>> Listar()
        {
            var datos = await _context.Notificaciones.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<NotificacioneRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.Notificaciones.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<NotificacioneRespuestaDTO>> Crear(NotificacioneCrearDTO request)
        {
            var entidad = new Notificacione
            {
                UsuarioId = request.UsuarioId,
                Titulo = request.Titulo,
                Mensaje = request.Mensaje,
                Leida = request.Leida,
                FechaCreacion = request.FechaCreacion,
            };

            _context.Notificaciones.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.NotificacionId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, NotificacioneActualizarDTO request)
        {
            var entidad = await _context.Notificaciones.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.Titulo = request.Titulo;
            entidad.Mensaje = request.Mensaje;
            entidad.Leida = request.Leida;
            entidad.FechaCreacion = request.FechaCreacion;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.Notificaciones.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.Notificaciones.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static NotificacioneRespuestaDTO ConvertirRespuesta(Notificacione entidad)
        {
            return new NotificacioneRespuestaDTO
            {
                NotificacionId = entidad.NotificacionId,
                UsuarioId = entidad.UsuarioId,
                Titulo = entidad.Titulo,
                Mensaje = entidad.Mensaje,
                Leida = entidad.Leida,
                FechaCreacion = entidad.FechaCreacion,
            };
        }
    }
}
