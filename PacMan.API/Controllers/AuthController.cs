using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.API.Helpers;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly VentasContext _context;

        public AuthController(VentasContext context)
        {
            _context = context;
        }

        [HttpPost("Registro")]
        public async Task<ActionResult<UsuarioRespuestaDTO>> Registro(UsuarioRegistroDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreUsuario) ||
                string.IsNullOrWhiteSpace(request.Correo) ||
                string.IsNullOrWhiteSpace(request.Contrasena))
            {
                return BadRequest("Nombre de usuario, correo y contraseña son obligatorios.");
            }

            var existeCorreo = await _context.Usuarios.AnyAsync(x => x.Correo == request.Correo);
            if (existeCorreo)
            {
                return BadRequest("El correo ya está registrado.");
            }

            var existeUsuario = await _context.Usuarios.AnyAsync(x => x.NombreUsuario == request.NombreUsuario);
            if (existeUsuario)
            {
                return BadRequest("El nombre de usuario ya existe.");
            }

            var usuario = new Usuario
            {
                NombreUsuario = request.NombreUsuario,
                Correo = request.Correo,
                ContrasenaHash = SeguridadHelper.GenerarHashSHA256(request.Contrasena),
                FotoPerfil = request.FotoPerfil,
                Nivel = 1,
                OroActual = 0,
                EstadoCuenta = "Activo",
                FechaRegistro = DateTime.Now,
                UltimoAcceso = null
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            _context.ConfiguracionUsuarios.Add(new ConfiguracionUsuario
            {
                UsuarioId = usuario.UsuarioId,
                VolumenMusica = 50,
                VolumenEfectos = 50,
                Idioma = "Español",
                Notificaciones = true
            });

            _context.EstadisticasJugadors.Add(new EstadisticasJugador
            {
                UsuarioId = usuario.UsuarioId,
                PartidasJugadas = 0,
                PartidasGanadas = 0,
                PartidasPerdidas = 0,
                FrutasConsumidas = 0,
                OroGanado = 0
            });

            _context.RankingGlobals.Add(new RankingGlobal
            {
                UsuarioId = usuario.UsuarioId,
                Puntos = 0,
                PosicionActual = null,
                FechaActualizacion = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return Ok(ConvertirUsuario(usuario));
        }
        [HttpPost("Login")]
        public async Task<ActionResult<UsuarioRespuestaDTO>> Login(LoginDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.Correo) ||
                string.IsNullOrWhiteSpace(request.Contrasena))
            {
                return BadRequest("Correo y contraseña son obligatorios.");
            }

            string contrasenaHash = SeguridadHelper.GenerarHashSHA256(request.Contrasena);

            Usuario? usuario = await _context.Usuarios.FirstOrDefaultAsync(x =>
                x.Correo == request.Correo &&
                x.ContrasenaHash == contrasenaHash &&
                x.EstadoCuenta == "Activo");

            if (usuario == null)
            {
                return Unauthorized("Credenciales incorrectas o cuenta inactiva.");
            }

            usuario.UltimoAcceso = DateTime.Now;

            string userAgent = Request.Headers["User-Agent"].ToString();

            string dispositivo = "Desconocido";
            string sistemaOperativo = "Desconocido";

            if (userAgent.Contains("Android"))
            {
                dispositivo = "Android";
                sistemaOperativo = "Android";
            }
            else if (userAgent.Contains("iPhone"))
            {
                dispositivo = "iPhone";
                sistemaOperativo = "iOS";
            }
            else if (userAgent.Contains("Windows"))
            {
                dispositivo = "PC";
                sistemaOperativo = "Windows";
            }
            else if (userAgent.Contains("Mac"))
            {
                dispositivo = "Mac";
                sistemaOperativo = "macOS";
            }
            else if (userAgent.Contains("Linux"))
            {
                dispositivo = "Linux";
                sistemaOperativo = "Linux";
            }

            string direccionIp =
                HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

            _context.HistorialAccesos.Add(new HistorialAcceso
            {
                UsuarioId = usuario.UsuarioId,
                FechaIngreso = DateTime.Now,
                DireccionIp = direccionIp,
                Dispositivo = dispositivo,
                SistemaOperativo = sistemaOperativo
            });

            await _context.SaveChangesAsync();

            return Ok(ConvertirUsuario(usuario));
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
