using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfiguracionUsuariosController : ControllerBase
    {
        private readonly VentasContext _context;

        public ConfiguracionUsuariosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConfiguracionUsuarioRespuestaDTO>>> Listar()
        {
            var datos = await _context.ConfiguracionUsuarios.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<ConfiguracionUsuarioRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.ConfiguracionUsuarios.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<ConfiguracionUsuarioRespuestaDTO>> Crear(ConfiguracionUsuarioCrearDTO request)
        {
            var entidad = new ConfiguracionUsuario
            {
                UsuarioId = request.UsuarioId,
                VolumenMusica = request.VolumenMusica,
                VolumenEfectos = request.VolumenEfectos,
                Idioma = request.Idioma,
                Notificaciones = request.Notificaciones,
            };

            _context.ConfiguracionUsuarios.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.ConfiguracionId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, ConfiguracionUsuarioActualizarDTO request)
        {
            var entidad = await _context.ConfiguracionUsuarios.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.VolumenMusica = request.VolumenMusica;
            entidad.VolumenEfectos = request.VolumenEfectos;
            entidad.Idioma = request.Idioma;
            entidad.Notificaciones = request.Notificaciones;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.ConfiguracionUsuarios.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.ConfiguracionUsuarios.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static ConfiguracionUsuarioRespuestaDTO ConvertirRespuesta(ConfiguracionUsuario entidad)
        {
            return new ConfiguracionUsuarioRespuestaDTO
            {
                ConfiguracionId = entidad.ConfiguracionId,
                UsuarioId = entidad.UsuarioId,
                VolumenMusica = entidad.VolumenMusica,
                VolumenEfectos = entidad.VolumenEfectos,
                Idioma = entidad.Idioma,
                Notificaciones = entidad.Notificaciones,
            };
        }
    }
}
