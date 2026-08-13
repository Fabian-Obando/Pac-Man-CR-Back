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

        public ConfiguracionUsuariosController(
            VentasContext context)
        {
            _context = context;
        }


        /* =========================================================
           LISTAR TODAS LAS CONFIGURACIONES
        ========================================================= */

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ConfiguracionUsuarioRespuestaDTO>>> Listar()
        {
            var datos =
                await _context.ConfiguracionUsuarios
                    .AsNoTracking()
                    .ToListAsync();

            return Ok(
                datos.Select(ConvertirRespuesta)
            );
        }


        /* =========================================================
           BUSCAR POR ID DE CONFIGURACIÓN
        ========================================================= */

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ConfiguracionUsuarioRespuestaDTO>> Buscar(
            int id)
        {
            var entidad =
                await _context.ConfiguracionUsuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.ConfiguracionId == id);

            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }

            return Ok(
                ConvertirRespuesta(entidad)
            );
        }


        /* =========================================================
           OBTENER CONFIGURACIÓN POR USUARIO

           Si el usuario todavía no tiene configuración,
           se crea automáticamente con valores por defecto.
        ========================================================= */

        [HttpGet("usuario/{usuarioId:int}")]
        public async Task<ActionResult<ConfiguracionUsuarioRespuestaDTO>> ObtenerPorUsuario(
            int usuarioId)
        {
            if (usuarioId <= 0)
            {
                return BadRequest(
                    "El identificador del usuario no es válido."
                );
            }


            var usuarioExiste =
                await _context.Usuarios
                    .AnyAsync(x =>
                        x.UsuarioId == usuarioId);

            if (!usuarioExiste)
            {
                return NotFound(
                    "Usuario no encontrado."
                );
            }


            var configuracion =
                await _context.ConfiguracionUsuarios
                    .FirstOrDefaultAsync(x =>
                        x.UsuarioId == usuarioId);


            /*
             * Si es un usuario nuevo, creamos su configuración.
             */
            if (configuracion == null)
            {
                configuracion =
                    new ConfiguracionUsuario
                    {
                        UsuarioId = usuarioId,

                        VolumenMusica = 70,

                        VolumenEfectos = 80,

                        Idioma = "Español",

                        Notificaciones = true
                    };


                _context.ConfiguracionUsuarios.Add(
                    configuracion
                );


                await _context.SaveChangesAsync();
            }


            return Ok(
                ConvertirRespuesta(configuracion)
            );
        }


        /* =========================================================
           CREAR
        ========================================================= */

        [HttpPost]
        public async Task<ActionResult<ConfiguracionUsuarioRespuestaDTO>> Crear(
            ConfiguracionUsuarioCrearDTO request)
        {
            var usuarioExiste =
                await _context.Usuarios
                    .AnyAsync(x =>
                        x.UsuarioId ==
                        request.UsuarioId);

            if (!usuarioExiste)
            {
                return NotFound(
                    "Usuario no encontrado."
                );
            }


            var yaExiste =
                await _context.ConfiguracionUsuarios
                    .AnyAsync(x =>
                        x.UsuarioId ==
                        request.UsuarioId);

            if (yaExiste)
            {
                return Conflict(
                    "El usuario ya posee una configuración."
                );
            }


            var entidad =
                new ConfiguracionUsuario
                {
                    UsuarioId =
                        request.UsuarioId,

                    VolumenMusica =
                        LimitarVolumen(
                            request.VolumenMusica
                        ),

                    VolumenEfectos =
                        LimitarVolumen(
                            request.VolumenEfectos
                        ),

                    Idioma =
                        NormalizarIdioma(
                            request.Idioma
                        ),

                    Notificaciones =
                        request.Notificaciones
                };


            _context.ConfiguracionUsuarios.Add(
                entidad
            );


            await _context.SaveChangesAsync();


            return CreatedAtAction(
                nameof(Buscar),
                new
                {
                    id =
                        entidad.ConfiguracionId
                },
                ConvertirRespuesta(entidad)
            );
        }


        /* =========================================================
           ACTUALIZAR POR ID DE CONFIGURACIÓN
        ========================================================= */

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            ConfiguracionUsuarioActualizarDTO request)
        {
            var entidad =
                await _context.ConfiguracionUsuarios
                    .FindAsync(id);


            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            entidad.UsuarioId =
                request.UsuarioId;


            entidad.VolumenMusica =
                LimitarVolumen(
                    request.VolumenMusica
                );


            entidad.VolumenEfectos =
                LimitarVolumen(
                    request.VolumenEfectos
                );


            entidad.Idioma =
                NormalizarIdioma(
                    request.Idioma
                );


            entidad.Notificaciones =
                request.Notificaciones;


            await _context.SaveChangesAsync();


            return NoContent();
        }


        /* =========================================================
           GUARDAR CONFIGURACIÓN POR USUARIO

           Endpoint pensado directamente para Front / Android.
        ========================================================= */

        [HttpPut("usuario/{usuarioId:int}")]
        public async Task<ActionResult<ConfiguracionUsuarioRespuestaDTO>> GuardarPorUsuario(
            int usuarioId,
            ConfiguracionUsuarioActualizarDTO request)
        {
            if (usuarioId <= 0)
            {
                return BadRequest(
                    "El identificador del usuario no es válido."
                );
            }


            var usuarioExiste =
                await _context.Usuarios
                    .AnyAsync(x =>
                        x.UsuarioId == usuarioId);

            if (!usuarioExiste)
            {
                return NotFound(
                    "Usuario no encontrado."
                );
            }


            var configuracion =
                await _context.ConfiguracionUsuarios
                    .FirstOrDefaultAsync(x =>
                        x.UsuarioId == usuarioId);


            /*
             * Si no existe, la creamos.
             */
            if (configuracion == null)
            {
                configuracion =
                    new ConfiguracionUsuario
                    {
                        UsuarioId =
                            usuarioId
                    };


                _context.ConfiguracionUsuarios.Add(
                    configuracion
                );
            }


            configuracion.UsuarioId =
                usuarioId;


            configuracion.VolumenMusica =
                LimitarVolumen(
                    request.VolumenMusica
                );


            configuracion.VolumenEfectos =
                LimitarVolumen(
                    request.VolumenEfectos
                );


            configuracion.Idioma =
                NormalizarIdioma(
                    request.Idioma
                );


            configuracion.Notificaciones =
                request.Notificaciones;


            await _context.SaveChangesAsync();


            return Ok(
                ConvertirRespuesta(
                    configuracion
                )
            );
        }


        /* =========================================================
           ELIMINAR
        ========================================================= */

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(
            int id)
        {
            var entidad =
                await _context.ConfiguracionUsuarios
                    .FindAsync(id);


            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            _context.ConfiguracionUsuarios.Remove(
                entidad
            );


            await _context.SaveChangesAsync();


            return NoContent();
        }


        /* =========================================================
           LIMITAR VOLUMEN

           Nunca permitimos valores menores a 0
           ni mayores a 100.
        ========================================================= */

        private static int LimitarVolumen(
            int volumen)
        {
            return Math.Clamp(
                volumen,
                0,
                100
            );
        }


        /* =========================================================
           NORMALIZAR IDIOMA
        ========================================================= */

        private static string NormalizarIdioma(
            string? idioma)
        {
            if (
                string.IsNullOrWhiteSpace(
                    idioma
                )
            )
            {
                return "Español";
            }


            var valor =
                idioma.Trim();


            if (
                valor.Equals(
                    "English",
                    StringComparison.OrdinalIgnoreCase
                ) ||
                valor.Equals(
                    "Inglés",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return "English";
            }


            return "Español";
        }


        /* =========================================================
           CONVERSIÓN
        ========================================================= */

        private static ConfiguracionUsuarioRespuestaDTO ConvertirRespuesta(
            ConfiguracionUsuario entidad)
        {
            return new ConfiguracionUsuarioRespuestaDTO
            {
                ConfiguracionId =
                    entidad.ConfiguracionId,

                UsuarioId =
                    entidad.UsuarioId,

                VolumenMusica =
                    entidad.VolumenMusica,

                VolumenEfectos =
                    entidad.VolumenEfectos,

                Idioma =
                    entidad.Idioma,

                Notificaciones =
                    entidad.Notificaciones
            };
        }
    }
}