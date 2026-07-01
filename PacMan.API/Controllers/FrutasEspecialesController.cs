using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FrutasEspecialesController : ControllerBase
    {
        private readonly VentasContext _context;

        public FrutasEspecialesController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FrutasEspecialeRespuestaDTO>>> Listar()
        {
            var datos = await _context.FrutasEspeciales.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<FrutasEspecialeRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.FrutasEspeciales.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<FrutasEspecialeRespuestaDTO>> Crear(FrutasEspecialeCrearDTO request)
        {
            var entidad = new FrutasEspeciale
            {
                NombreFruta = request.NombreFruta,
                TipoEfecto = request.TipoEfecto,
                ValorEfecto = request.ValorEfecto,
                DuracionSegundos = request.DuracionSegundos,
            };

            _context.FrutasEspeciales.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.FrutaId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, FrutasEspecialeActualizarDTO request)
        {
            var entidad = await _context.FrutasEspeciales.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.NombreFruta = request.NombreFruta;
            entidad.TipoEfecto = request.TipoEfecto;
            entidad.ValorEfecto = request.ValorEfecto;
            entidad.DuracionSegundos = request.DuracionSegundos;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.FrutasEspeciales.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.FrutasEspeciales.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static FrutasEspecialeRespuestaDTO ConvertirRespuesta(FrutasEspeciale entidad)
        {
            return new FrutasEspecialeRespuestaDTO
            {
                FrutaId = entidad.FrutaId,
                NombreFruta = entidad.NombreFruta,
                TipoEfecto = entidad.TipoEfecto,
                ValorEfecto = entidad.ValorEfecto,
                DuracionSegundos = entidad.DuracionSegundos,
            };
        }
    }
}
