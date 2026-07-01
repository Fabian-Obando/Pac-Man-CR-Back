using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportesJugadorsController : ControllerBase
    {
        private readonly VentasContext _context;

        public ReportesJugadorsController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReportesJugadorRespuestaDTO>>> Listar()
        {
            var datos = await _context.ReportesJugadors.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<ReportesJugadorRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.ReportesJugadors.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<ReportesJugadorRespuestaDTO>> Crear(ReportesJugadorCrearDTO request)
        {
            var entidad = new ReportesJugador
            {
                UsuarioReportadoId = request.UsuarioReportadoId,
                UsuarioReportaId = request.UsuarioReportaId,
                Motivo = request.Motivo,
                FechaReporte = request.FechaReporte,
                Estado = request.Estado,
            };

            _context.ReportesJugadors.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.ReporteId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, ReportesJugadorActualizarDTO request)
        {
            var entidad = await _context.ReportesJugadors.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioReportadoId = request.UsuarioReportadoId;
            entidad.UsuarioReportaId = request.UsuarioReportaId;
            entidad.Motivo = request.Motivo;
            entidad.FechaReporte = request.FechaReporte;
            entidad.Estado = request.Estado;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.ReportesJugadors.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.ReportesJugadors.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static ReportesJugadorRespuestaDTO ConvertirRespuesta(ReportesJugador entidad)
        {
            return new ReportesJugadorRespuestaDTO
            {
                ReporteId = entidad.ReporteId,
                UsuarioReportadoId = entidad.UsuarioReportadoId,
                UsuarioReportaId = entidad.UsuarioReportaId,
                Motivo = entidad.Motivo,
                FechaReporte = entidad.FechaReporte,
                Estado = entidad.Estado,
            };
        }
    }
}
