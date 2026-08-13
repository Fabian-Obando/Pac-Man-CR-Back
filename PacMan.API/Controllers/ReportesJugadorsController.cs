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

        public ReportesJugadorsController(
            VentasContext context
        )
        {
            _context = context;
        }

        /* =====================================================
           LISTAR TODOS LOS REPORTES
        ===================================================== */

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReportesJugadorRespuestaDTO>>> Listar()
        {
            var datos =
                await _context
                    .ReportesJugadors
                    .AsNoTracking()
                    .ToListAsync();

            var respuesta =
                datos.Select(
                    ConvertirRespuesta
                );

            return Ok(
                respuesta
            );
        }


        /* =====================================================
           BUSCAR REPORTE POR ID
        ===================================================== */

        [HttpGet("{id}")]
        public async Task<ActionResult<ReportesJugadorRespuestaDTO>> Buscar(
            int id
        )
        {
            var entidad =
                await _context
                    .ReportesJugadors
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x =>
                            x.ReporteId == id
                    );

            if (
                entidad == null
            )
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }

            return Ok(
                ConvertirRespuesta(
                    entidad
                )
            );
        }


        /* =====================================================
           CREAR REPORTE
        ===================================================== */

        [HttpPost]
        public async Task<ActionResult<ReportesJugadorRespuestaDTO>> Crear(
            ReportesJugadorCrearDTO request
        )
        {
            /* =================================================
               VALIDACIONES BÁSICAS
            ================================================= */

            if (
                request == null
            )
            {
                return BadRequest(
                    "Los datos del reporte son obligatorios."
                );
            }


            if (
                request.UsuarioReportadoId <= 0
            )
            {
                return BadRequest(
                    "El usuario reportado no es válido."
                );
            }


            if (
                request.UsuarioReportaId <= 0
            )
            {
                return BadRequest(
                    "El usuario que realiza el reporte no es válido."
                );
            }


            if (
                string.IsNullOrWhiteSpace(
                    request.Motivo
                )
            )
            {
                return BadRequest(
                    "Debe indicar el motivo del reporte."
                );
            }


            /* =================================================
               VALIDAR USUARIO REPORTADO
            ================================================= */

            var existeUsuarioReportado =
                await _context
                    .Usuarios
                    .AsNoTracking()
                    .AnyAsync(
                        x =>
                            x.UsuarioId ==
                            request.UsuarioReportadoId
                    );

            if (
                !existeUsuarioReportado
            )
            {
                return NotFound(
                    "El usuario reportado no existe."
                );
            }


            /* =================================================
               VALIDAR USUARIO QUE REPORTA
            ================================================= */

            var existeUsuarioReporta =
                await _context
                    .Usuarios
                    .AsNoTracking()
                    .AnyAsync(
                        x =>
                            x.UsuarioId ==
                            request.UsuarioReportaId
                    );

            if (
                !existeUsuarioReporta
            )
            {
                return NotFound(
                    "El usuario que realiza el reporte no existe."
                );
            }


            /* =================================================
               CREAR ENTIDAD
            ================================================= */

            var entidad =
                new ReportesJugador
                {
                    UsuarioReportadoId =
                        request.UsuarioReportadoId,

                    UsuarioReportaId =
                        request.UsuarioReportaId,

                    Motivo =
                        request.Motivo.Trim(),

                    FechaReporte =
                        request.FechaReporte == default
                            ? DateTime.Now
                            : request.FechaReporte,

                    Estado =
                        string.IsNullOrWhiteSpace(
                            request.Estado
                        )
                            ? "Pendiente"
                            : request.Estado.Trim()
                };


            _context
                .ReportesJugadors
                .Add(
                    entidad
                );


            await _context
                .SaveChangesAsync();


            return CreatedAtAction(
                nameof(Buscar),
                new
                {
                    id =
                        entidad.ReporteId
                },
                ConvertirRespuesta(
                    entidad
                )
            );
        }


        /* =====================================================
           ACTUALIZAR REPORTE
        ===================================================== */

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(
            int id,
            ReportesJugadorActualizarDTO request
        )
        {
            var entidad =
                await _context
                    .ReportesJugadors
                    .FirstOrDefaultAsync(
                        x =>
                            x.ReporteId == id
                    );

            if (
                entidad == null
            )
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            if (
                request.UsuarioReportadoId <= 0
            )
            {
                return BadRequest(
                    "El usuario reportado no es válido."
                );
            }


            if (
                request.UsuarioReportaId <= 0
            )
            {
                return BadRequest(
                    "El usuario que realiza el reporte no es válido."
                );
            }


            if (
                string.IsNullOrWhiteSpace(
                    request.Motivo
                )
            )
            {
                return BadRequest(
                    "Debe indicar el motivo del reporte."
                );
            }


            /* =================================================
               VALIDAR USUARIOS
            ================================================= */

            var existeUsuarioReportado =
                await _context
                    .Usuarios
                    .AsNoTracking()
                    .AnyAsync(
                        x =>
                            x.UsuarioId ==
                            request.UsuarioReportadoId
                    );


            if (
                !existeUsuarioReportado
            )
            {
                return NotFound(
                    "El usuario reportado no existe."
                );
            }


            var existeUsuarioReporta =
                await _context
                    .Usuarios
                    .AsNoTracking()
                    .AnyAsync(
                        x =>
                            x.UsuarioId ==
                            request.UsuarioReportaId
                    );


            if (
                !existeUsuarioReporta
            )
            {
                return NotFound(
                    "El usuario que realiza el reporte no existe."
                );
            }


            /* =================================================
               ACTUALIZAR
            ================================================= */

            entidad.UsuarioReportadoId =
                request.UsuarioReportadoId;


            entidad.UsuarioReportaId =
                request.UsuarioReportaId;


            entidad.Motivo =
                request.Motivo.Trim();


            entidad.FechaReporte =
                request.FechaReporte == default
                    ? entidad.FechaReporte
                    : request.FechaReporte;


            entidad.Estado =
                string.IsNullOrWhiteSpace(
                    request.Estado
                )
                    ? entidad.Estado
                    : request.Estado.Trim();


            await _context
                .SaveChangesAsync();


            return NoContent();
        }


        /* =====================================================
           ELIMINAR REPORTE
        ===================================================== */

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(
            int id
        )
        {
            var entidad =
                await _context
                    .ReportesJugadors
                    .FirstOrDefaultAsync(
                        x =>
                            x.ReporteId == id
                    );

            if (
                entidad == null
            )
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            _context
                .ReportesJugadors
                .Remove(
                    entidad
                );


            await _context
                .SaveChangesAsync();


            return NoContent();
        }


        /* =====================================================
           CONVERTIR ENTIDAD A DTO
        ===================================================== */

        private static ReportesJugadorRespuestaDTO ConvertirRespuesta(
            ReportesJugador entidad
        )
        {
            return new ReportesJugadorRespuestaDTO
            {
                ReporteId =
                    entidad.ReporteId,

                UsuarioReportadoId =
                    entidad.UsuarioReportadoId,

                UsuarioReportaId =
                    entidad.UsuarioReportaId,

                Motivo =
                    entidad.Motivo,

                FechaReporte =
                    entidad.FechaReporte,

                Estado =
                    entidad.Estado
            };
        }
    }
}