using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AmigosController : ControllerBase
    {
        private readonly VentasContext _context;


        public AmigosController(
            VentasContext context)
        {
            _context = context;
        }


        /* =========================================================
           OBTENER AMIGOS Y SOLICITUDES DE UN USUARIO
        ========================================================= */

        [HttpGet("usuario/{usuarioId:int}")]
        public async Task<ActionResult<IEnumerable<AmigoRespuestaDTO>>>
            ObtenerAmigosPorUsuario(
                int usuarioId)
        {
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


            var relaciones =
                await _context.Amigos
                    .AsNoTracking()
                    .Where(x =>
                        x.UsuarioId == usuarioId ||
                        x.UsuarioAmigoId == usuarioId)
                    .OrderByDescending(x =>
                        x.FechaAgregado)
                    .ToListAsync();


            var idsOtrosUsuarios =
                relaciones
                    .Select(x =>
                        x.UsuarioId == usuarioId
                            ? x.UsuarioAmigoId
                            : x.UsuarioId)
                    .Distinct()
                    .ToList();


            var usuarios =
                await _context.Usuarios
                    .AsNoTracking()
                    .Where(x =>
                        idsOtrosUsuarios.Contains(
                            x.UsuarioId))
                    .ToDictionaryAsync(
                        x => x.UsuarioId
                    );


            var respuesta =
                relaciones.Select(relacion =>
                {
                    int otroUsuarioId =
                        relacion.UsuarioId == usuarioId
                            ? relacion.UsuarioAmigoId
                            : relacion.UsuarioId;


                    usuarios.TryGetValue(
                        otroUsuarioId,
                        out var otroUsuario
                    );


                    return new AmigoRespuestaDTO
                    {
                        AmigoId =
                            relacion.AmigoId,

                        UsuarioId =
                            relacion.UsuarioId,

                        UsuarioAmigoId =
                            relacion.UsuarioAmigoId,

                        FechaAgregado =
                            relacion.FechaAgregado,

                        EstadoAmistad =
                            relacion.EstadoAmistad,

                        OtroUsuarioId =
                            otroUsuarioId,

                        NombreUsuario =
                            otroUsuario?.NombreUsuario
                            ?? "Jugador",

                        Correo =
                            otroUsuario?.Correo
                            ?? string.Empty,

                        FotoPerfil =
                            otroUsuario?.FotoPerfil,

                        Nivel =
                            otroUsuario?.Nivel
                            ?? 1,

                        /*
                         * Una solicitud es recibida cuando
                         * el usuario actual está en
                         * UsuarioAmigoId.
                         */
                        SolicitudRecibida =
                            relacion.EstadoAmistad == "Pendiente" &&
                            relacion.UsuarioAmigoId == usuarioId
                    };
                })
                .ToList();


            return Ok(respuesta);
        }


        /* =========================================================
           BUSCAR USUARIOS

           Permite buscar por:
           - nombre
           - correo
        ========================================================= */

        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<UsuarioBusquedaAmigoDTO>>>
            BuscarUsuarios(
                [FromQuery] int usuarioId,
                [FromQuery] string termino)
        {
            if (
                usuarioId <= 0 ||
                string.IsNullOrWhiteSpace(termino)
            )
            {
                return Ok(
                    Array.Empty<UsuarioBusquedaAmigoDTO>()
                );
            }


            string texto =
                termino
                    .Trim()
                    .ToLower();


            var usuarios =
                await _context.Usuarios
                    .AsNoTracking()
                    .Where(x =>
                        x.UsuarioId != usuarioId &&
                        (
                            x.NombreUsuario
                                .ToLower()
                                .Contains(texto)
                            ||
                            x.Correo
                                .ToLower()
                                .Contains(texto)
                        ))
                    .OrderBy(x =>
                        x.NombreUsuario)
                    .Take(20)
                    .Select(x =>
                        new UsuarioBusquedaAmigoDTO
                        {
                            UsuarioId =
                                x.UsuarioId,

                            NombreUsuario =
                                x.NombreUsuario,

                            Correo =
                                x.Correo,

                            FotoPerfil =
                                x.FotoPerfil,

                            Nivel =
                                x.Nivel
                        })
                    .ToListAsync();


            return Ok(usuarios);
        }


        /* =========================================================
           ENVIAR SOLICITUD
        ========================================================= */

        [HttpPost("solicitud")]
        public async Task<IActionResult> EnviarSolicitud(
            SolicitudAmigoDTO request)
        {
            if (
                request.UsuarioId <= 0 ||
                request.UsuarioAmigoId <= 0
            )
            {
                return BadRequest(
                    "Los usuarios indicados no son válidos."
                );
            }


            if (
                request.UsuarioId ==
                request.UsuarioAmigoId
            )
            {
                return BadRequest(
                    "No puedes agregarte a ti mismo como amigo."
                );
            }


            var usuariosExisten =
                await _context.Usuarios
                    .CountAsync(x =>
                        x.UsuarioId == request.UsuarioId ||
                        x.UsuarioId == request.UsuarioAmigoId);


            if (usuariosExisten < 2)
            {
                return BadRequest(
                    "Uno de los usuarios no existe."
                );
            }


            var solicitudExiste =
                await _context.Amigos
                    .AnyAsync(x =>
                        (
                            x.UsuarioId ==
                                request.UsuarioId
                            &&
                            x.UsuarioAmigoId ==
                                request.UsuarioAmigoId
                        )
                        ||
                        (
                            x.UsuarioId ==
                                request.UsuarioAmigoId
                            &&
                            x.UsuarioAmigoId ==
                                request.UsuarioId
                        ));


            if (solicitudExiste)
            {
                return Conflict(
                    "Ya existe una solicitud o amistad entre estos usuarios."
                );
            }


            var amigo =
                new Amigo
                {
                    UsuarioId =
                        request.UsuarioId,

                    UsuarioAmigoId =
                        request.UsuarioAmigoId,

                    FechaAgregado =
                        DateTime.Now,

                    EstadoAmistad =
                        "Pendiente"
                };


            _context.Amigos.Add(amigo);

            await _context.SaveChangesAsync();


            return Ok(
                new
                {
                    mensaje =
                        "Solicitud de amistad enviada correctamente."
                }
            );
        }


        /* =========================================================
           ACEPTAR SOLICITUD
        ========================================================= */

        [HttpPut("{id:int}/aceptar")]
        public async Task<IActionResult> AceptarSolicitud(
            int id)
        {
            var amigo =
                await _context.Amigos
                    .FindAsync(id);


            if (amigo == null)
            {
                return NotFound(
                    "Solicitud no encontrada."
                );
            }


            if (
                amigo.EstadoAmistad ==
                "Aceptada"
            )
            {
                return BadRequest(
                    "La solicitud ya fue aceptada."
                );
            }


            amigo.EstadoAmistad =
                "Aceptada";


            await _context.SaveChangesAsync();


            return Ok(
                new
                {
                    mensaje =
                        "Solicitud aceptada correctamente."
                }
            );
        }


        /* =========================================================
           ELIMINAR / RECHAZAR

           Sirve tanto para:
           - rechazar una solicitud
           - cancelar una solicitud
           - eliminar un amigo
        ========================================================= */

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> EliminarAmistad(
            int id)
        {
            var amigo =
                await _context.Amigos
                    .FindAsync(id);


            if (amigo == null)
            {
                return NotFound(
                    "Solicitud o amistad no encontrada."
                );
            }


            _context.Amigos.Remove(
                amigo
            );


            await _context.SaveChangesAsync();


            return Ok(
                new
                {
                    mensaje =
                        "Registro de amistad eliminado correctamente."
                }
            );
        }
    }
}