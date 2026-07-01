using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly VentasContext _context;

        public UsuariosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioRespuestaDTO>>> ObtenerUsuarios()
        {
            var usuarios = await _context.Usuarios.AsNoTracking()
                .Select(usuario => new UsuarioRespuestaDTO
                {
                    UsuarioId = usuario.UsuarioId,
                    NombreUsuario = usuario.NombreUsuario,
                    Correo = usuario.Correo,
                    FotoPerfil = usuario.FotoPerfil,
                    Nivel = usuario.Nivel,
                    OroActual = usuario.OroActual,
                    EstadoCuenta = usuario.EstadoCuenta,
                    FechaRegistro = usuario.FechaRegistro,
                    UltimoAcceso = usuario.UltimoAcceso
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioRespuestaDTO>> ObtenerUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound("Usuario no encontrado.");
            return Ok(ConvertirUsuario(usuario));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarUsuario(int id, UsuarioActualizarDTO request)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound("Usuario no encontrado.");

            var correoExiste = await _context.Usuarios.AnyAsync(x => x.Correo == request.Correo && x.UsuarioId != id);
            if (correoExiste) return BadRequest("El correo ya está registrado por otro usuario.");

            var nombreExiste = await _context.Usuarios.AnyAsync(x => x.NombreUsuario == request.NombreUsuario && x.UsuarioId != id);
            if (nombreExiste) return BadRequest("El nombre de usuario ya está registrado por otro usuario.");

            usuario.NombreUsuario = request.NombreUsuario;
            usuario.Correo = request.Correo;
            usuario.FotoPerfil = request.FotoPerfil;
            usuario.EstadoCuenta = request.EstadoCuenta;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}/sumar-oro/{cantidad}")]
        public async Task<IActionResult> SumarOro(int id, int cantidad)
        {
            if (cantidad <= 0) return BadRequest("La cantidad debe ser mayor a cero.");
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound("Usuario no encontrado.");

            usuario.OroActual += cantidad;
            _context.TransaccionesOros.Add(new TransaccionesOro
            {
                UsuarioId = id,
                Cantidad = cantidad,
                TipoMovimiento = "Ingreso",
                Descripcion = "Oro agregado desde API",
                FechaMovimiento = DateTime.Now
            });
            await _context.SaveChangesAsync();
            return Ok(ConvertirUsuario(usuario));
        }

        [HttpPut("{id}/subir-nivel")]
        public async Task<IActionResult> SubirNivel(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound("Usuario no encontrado.");

            usuario.Nivel += 1;
            await _context.SaveChangesAsync();
            return Ok(ConvertirUsuario(usuario));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DesactivarUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound("Usuario no encontrado.");

            usuario.EstadoCuenta = "Inactivo";
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static UsuarioRespuestaDTO ConvertirUsuario(Usuario usuario)
        {
            return new UsuarioRespuestaDTO
            {
                UsuarioId = usuario.UsuarioId,
                NombreUsuario = usuario.NombreUsuario,
                Correo = usuario.Correo,
                FotoPerfil = usuario.FotoPerfil,
                Nivel = usuario.Nivel,
                OroActual = usuario.OroActual,
                EstadoCuenta = usuario.EstadoCuenta,
                FechaRegistro = usuario.FechaRegistro,
                UltimoAcceso = usuario.UltimoAcceso
            };
        }
    }
}
