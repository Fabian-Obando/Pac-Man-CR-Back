using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistorialAccesosController : ControllerBase
    {
        private readonly VentasContext _context;

        public HistorialAccesosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistorialAccesoRespuestaDTO>>> Listar()
        {
            var datos = await _context.HistorialAccesos.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<HistorialAccesoRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.HistorialAccesos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<HistorialAccesoRespuestaDTO>> Crear(HistorialAccesoCrearDTO request)
        {
            var entidad = new HistorialAcceso
            {
                UsuarioId = request.UsuarioId,
                FechaIngreso = request.FechaIngreso,
                DireccionIp = request.DireccionIp,
                Dispositivo = request.Dispositivo,
                SistemaOperativo = request.SistemaOperativo,
            };

            _context.HistorialAccesos.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.AccesoId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, HistorialAccesoActualizarDTO request)
        {
            var entidad = await _context.HistorialAccesos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.FechaIngreso = request.FechaIngreso;
            entidad.DireccionIp = request.DireccionIp;
            entidad.Dispositivo = request.Dispositivo;
            entidad.SistemaOperativo = request.SistemaOperativo;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.HistorialAccesos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.HistorialAccesos.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static HistorialAccesoRespuestaDTO ConvertirRespuesta(HistorialAcceso entidad)
        {
            return new HistorialAccesoRespuestaDTO
            {
                AccesoId = entidad.AccesoId,
                UsuarioId = entidad.UsuarioId,
                FechaIngreso = entidad.FechaIngreso,
                DireccionIp = entidad.DireccionIp,
                Dispositivo = entidad.Dispositivo,
                SistemaOperativo = entidad.SistemaOperativo,
            };
        }
    }
}
