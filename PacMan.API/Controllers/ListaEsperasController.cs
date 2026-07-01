using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListaEsperasController : ControllerBase
    {
        private readonly VentasContext _context;

        public ListaEsperasController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ListaEsperaRespuestaDTO>>> Listar()
        {
            var datos = await _context.ListaEsperas.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<ListaEsperaRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.ListaEsperas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<ListaEsperaRespuestaDTO>> Crear(ListaEsperaCrearDTO request)
        {
            var entidad = new ListaEspera
            {
                UsuarioId = request.UsuarioId,
                FechaIngreso = request.FechaIngreso,
                EstadoEspera = request.EstadoEspera,
            };

            _context.ListaEsperas.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.EsperaId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, ListaEsperaActualizarDTO request)
        {
            var entidad = await _context.ListaEsperas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.FechaIngreso = request.FechaIngreso;
            entidad.EstadoEspera = request.EstadoEspera;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.ListaEsperas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.ListaEsperas.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static ListaEsperaRespuestaDTO ConvertirRespuesta(ListaEspera entidad)
        {
            return new ListaEsperaRespuestaDTO
            {
                EsperaId = entidad.EsperaId,
                UsuarioId = entidad.UsuarioId,
                FechaIngreso = entidad.FechaIngreso,
                EstadoEspera = entidad.EstadoEspera,
            };
        }
    }
}
