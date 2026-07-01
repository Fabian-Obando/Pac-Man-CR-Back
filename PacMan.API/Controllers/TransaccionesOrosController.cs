using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaccionesOrosController : ControllerBase
    {
        private readonly VentasContext _context;

        public TransaccionesOrosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransaccionesOroRespuestaDTO>>> Listar()
        {
            var datos = await _context.TransaccionesOros.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<TransaccionesOroRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.TransaccionesOros.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<TransaccionesOroRespuestaDTO>> Crear(TransaccionesOroCrearDTO request)
        {
            var entidad = new TransaccionesOro
            {
                UsuarioId = request.UsuarioId,
                Cantidad = request.Cantidad,
                TipoMovimiento = request.TipoMovimiento,
                Descripcion = request.Descripcion,
                FechaMovimiento = request.FechaMovimiento,
            };

            _context.TransaccionesOros.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.TransaccionId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, TransaccionesOroActualizarDTO request)
        {
            var entidad = await _context.TransaccionesOros.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.Cantidad = request.Cantidad;
            entidad.TipoMovimiento = request.TipoMovimiento;
            entidad.Descripcion = request.Descripcion;
            entidad.FechaMovimiento = request.FechaMovimiento;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.TransaccionesOros.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.TransaccionesOros.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static TransaccionesOroRespuestaDTO ConvertirRespuesta(TransaccionesOro entidad)
        {
            return new TransaccionesOroRespuestaDTO
            {
                TransaccionId = entidad.TransaccionId,
                UsuarioId = entidad.UsuarioId,
                Cantidad = entidad.Cantidad,
                TipoMovimiento = entidad.TipoMovimiento,
                Descripcion = entidad.Descripcion,
                FechaMovimiento = entidad.FechaMovimiento,
            };
        }
    }
}
