using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventarioJugadorsController : ControllerBase
    {
        private readonly VentasContext _context;

        public InventarioJugadorsController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventarioJugadorRespuestaDTO>>> Listar()
        {
            var datos = await _context.InventarioJugadors.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<InventarioJugadorRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.InventarioJugadors.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<InventarioJugadorRespuestaDTO>> Crear(InventarioJugadorCrearDTO request)
        {
            var entidad = new InventarioJugador
            {
                UsuarioId = request.UsuarioId,
                TipoObjeto = request.TipoObjeto,
                NombreObjeto = request.NombreObjeto,
                Cantidad = request.Cantidad,
                FechaObtencion = request.FechaObtencion,
            };

            _context.InventarioJugadors.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.InventarioId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, InventarioJugadorActualizarDTO request)
        {
            var entidad = await _context.InventarioJugadors.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.TipoObjeto = request.TipoObjeto;
            entidad.NombreObjeto = request.NombreObjeto;
            entidad.Cantidad = request.Cantidad;
            entidad.FechaObtencion = request.FechaObtencion;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.InventarioJugadors.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.InventarioJugadors.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static InventarioJugadorRespuestaDTO ConvertirRespuesta(InventarioJugador entidad)
        {
            return new InventarioJugadorRespuestaDTO
            {
                InventarioId = entidad.InventarioId,
                UsuarioId = entidad.UsuarioId,
                TipoObjeto = entidad.TipoObjeto,
                NombreObjeto = entidad.NombreObjeto,
                Cantidad = entidad.Cantidad,
                FechaObtencion = entidad.FechaObtencion,
            };
        }
    }
}
