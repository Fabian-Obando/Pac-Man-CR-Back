using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.API.Email;
using PacMan.API.Email.PacMan.API.Email;
using PacMan.API.Helpers;
using PacMan.Dominio.Entidades;
using System.Net;
using System.Net.Mail;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly VentasContext _context;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        private readonly ITimeLimitedDataProtector _protectorVerificacion;
        private readonly ITimeLimitedDataProtector _protectorRecuperacion;

        private const string EstadoActivo = "Activo";
        private const string EstadoPendiente = "Pendiente";
        private const string EstadoInactivo = "Inactivo";
        private const string EstadoBloqueado = "Bloqueado";

        public AuthController(
            VentasContext context,
            IEmailService emailService,
            IDataProtectionProvider dataProtectionProvider,
            IConfiguration configuration,
            ILogger<AuthController> logger)
        {
            _context = context;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;

            _protectorVerificacion = dataProtectionProvider
                .CreateProtector("PacManCR.Auth.VerificacionCorreo.v1")
                .ToTimeLimitedDataProtector();

            _protectorRecuperacion = dataProtectionProvider
                .CreateProtector("PacManCR.Auth.RecuperacionPassword.v1")
                .ToTimeLimitedDataProtector();
        }

        /* =========================================================
           REGISTRO
        ========================================================= */

        [HttpPost("Registro")]
        public async Task<ActionResult<UsuarioRespuestaDTO>> Registro(
            [FromBody] UsuarioRegistroDTO request)
        {
            if (request == null)
            {
                return BadRequest("Debe enviar los datos del usuario.");
            }

            string nombreUsuario = LimpiarNombreUsuario(request.NombreUsuario);
            string correo = NormalizarCorreo(request.Correo);
            string contrasena = request.Contrasena ?? string.Empty;

            string? errorValidacion = ValidarRegistro(
                nombreUsuario,
                correo,
                contrasena);

            if (errorValidacion != null)
            {
                return BadRequest(errorValidacion);
            }

            bool existeCorreo = await _context.Usuarios
                .AsNoTracking()
                .AnyAsync(usuario =>
                    usuario.Correo.ToLower() == correo);

            if (existeCorreo)
            {
                return Conflict("El correo ya está registrado.");
            }

            string nombreNormalizado = nombreUsuario.ToLower();

            bool existeNombreUsuario = await _context.Usuarios
                .AsNoTracking()
                .AnyAsync(usuario =>
                    usuario.NombreUsuario.ToLower() == nombreNormalizado);

            if (existeNombreUsuario)
            {
                return Conflict("El nombre de usuario ya existe.");
            }

            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                DateTime fechaActual = DateTime.UtcNow;

                var usuario = new Usuario
                {
                    NombreUsuario = nombreUsuario,
                    Correo = correo,

                    /*
                     * Se mantiene SHA-256 para conservar compatibilidad
                     * con las cuentas existentes del proyecto.
                     */
                    ContrasenaHash =
                        SeguridadHelper.GenerarHashSHA256(contrasena),

                    FotoPerfil = LimpiarFotoPerfil(request.FotoPerfil),
                    Nivel = 1,
                    OroActual = 0,

                    /*
                     * La cuenta no puede iniciar sesión hasta que
                     * confirme el correo.
                     */
                    EstadoCuenta = EstadoPendiente,

                    FechaRegistro = fechaActual,
                    UltimoAcceso = null
                };

                _context.Usuarios.Add(usuario);

                /*
                 * Guardamos primero para obtener UsuarioId.
                 */
                await _context.SaveChangesAsync();

                _context.ConfiguracionUsuarios.Add(
                    new ConfiguracionUsuario
                    {
                        UsuarioId = usuario.UsuarioId,
                        VolumenMusica = 50,
                        VolumenEfectos = 50,
                        Idioma = "Español",
                        Notificaciones = true
                    });

                _context.EstadisticasJugadors.Add(
                    new EstadisticasJugador
                    {
                        UsuarioId = usuario.UsuarioId,
                        PartidasJugadas = 0,
                        PartidasGanadas = 0,
                        PartidasPerdidas = 0,
                        FrutasConsumidas = 0,
                        OroGanado = 0
                    });

                _context.RankingGlobals.Add(
                    new RankingGlobal
                    {
                        UsuarioId = usuario.UsuarioId,
                        Puntos = 0,
                        PosicionActual = null,
                        FechaActualizacion = fechaActual
                    });

                await _context.SaveChangesAsync();

                string token = CrearTokenVerificacion(usuario);

                string enlace = CrearEnlaceFrontend(
                    "/verificar-correo",
                    token);

                bool correoEnviado =
                    await _emailService.EnviarCorreoVerificacionAsync(
                        usuario.Correo,
                        WebUtility.HtmlEncode(usuario.NombreUsuario),
                        enlace);

                if (!correoEnviado)
                {
                    await transaccion.RollbackAsync();

                    return StatusCode(
                        StatusCodes.Status503ServiceUnavailable,
                        "No se pudo enviar el correo de verificación. " +
                        "La cuenta no fue creada. Inténtelo nuevamente.");
                }

                await transaccion.CommitAsync();

                /*
                 * El frontend recibirá directamente el usuario,
                 * manteniendo compatibilidad con Auth.registro().
                 */
                return StatusCode(
                    StatusCodes.Status201Created,
                    ConvertirUsuario(usuario));
            }
            catch (DbUpdateException ex)
            {
                await transaccion.RollbackAsync();

                _logger.LogError(
                    ex,
                    "Error de base de datos registrando el correo {Correo}.",
                    correo);

                return Conflict(
                    "No fue posible registrar la cuenta. " +
                    "El correo o nombre de usuario podría estar registrado.");
            }
            catch (Exception ex)
            {
                await transaccion.RollbackAsync();

                _logger.LogError(
                    ex,
                    "Error inesperado registrando el correo {Correo}.",
                    correo);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Ocurrió un error al crear la cuenta.");
            }
        }

        /* =========================================================
           VERIFICAR CORREO
        ========================================================= */

        [HttpGet("VerificarCorreo")]
        public async Task<IActionResult> VerificarCorreo(
            [FromQuery] string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return BadRequest(
                    "El token de verificación es obligatorio.");
            }

            TokenVerificacionPayload payload;

            try
            {
                string contenido =
                    _protectorVerificacion.Unprotect(token);

                payload =
                    JsonSerializer.Deserialize<TokenVerificacionPayload>(
                        contenido)
                    ?? throw new InvalidOperationException(
                        "El token no contiene información válida.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Se recibió un token de verificación inválido o vencido.");

                return BadRequest(
                    "El enlace de verificación es inválido o ya venció.");
            }

            Usuario? usuario = await _context.Usuarios
                .FirstOrDefaultAsync(usuario =>
                    usuario.UsuarioId == payload.UsuarioId);

            if (usuario == null)
            {
                return NotFound("La cuenta ya no existe.");
            }

            if (!CorreosCoinciden(usuario.Correo, payload.Correo))
            {
                return BadRequest(
                    "El enlace no corresponde al correo de esta cuenta.");
            }

            if (EsCuentaActiva(usuario.EstadoCuenta))
            {
                return Ok(new
                {
                    mensaje = "El correo ya estaba verificado.",
                    usuario = ConvertirUsuario(usuario)
                });
            }

            if (EsEstadoBloqueado(usuario.EstadoCuenta))
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    "La cuenta se encuentra bloqueada.");
            }

            usuario.EstadoCuenta = EstadoActivo;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje =
                    "Correo verificado correctamente. Ya puede iniciar sesión.",

                usuario = ConvertirUsuario(usuario)
            });
        }

        /* =========================================================
           REENVIAR VERIFICACIÓN
        ========================================================= */

        [HttpPost("ReenviarVerificacion")]
        public async Task<IActionResult> ReenviarVerificacion(
            [FromBody] ReenviarVerificacionDTO request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Correo))
            {
                return BadRequest("El correo es obligatorio.");
            }

            string correo = NormalizarCorreo(request.Correo);

            /*
             * Respuesta genérica para no revelar públicamente
             * si una cuenta existe.
             */
            var respuestaGenerica = new
            {
                mensaje =
                    "Si existe una cuenta pendiente con ese correo, " +
                    "se enviará un nuevo enlace de verificación."
            };

            Usuario? usuario = await _context.Usuarios
                .FirstOrDefaultAsync(usuario =>
                    usuario.Correo.ToLower() == correo);

            if (usuario == null)
            {
                return Ok(respuestaGenerica);
            }

            if (EsCuentaActiva(usuario.EstadoCuenta))
            {
                return Ok(respuestaGenerica);
            }

            if (EsEstadoBloqueado(usuario.EstadoCuenta))
            {
                return Ok(respuestaGenerica);
            }

            string token = CrearTokenVerificacion(usuario);

            string enlace = CrearEnlaceFrontend(
                "/verificar-correo",
                token);

            bool enviado =
                await _emailService.EnviarCorreoVerificacionAsync(
                    usuario.Correo,
                    WebUtility.HtmlEncode(usuario.NombreUsuario),
                    enlace);

            if (!enviado)
            {
                _logger.LogWarning(
                    "No fue posible reenviar verificación al usuario {UsuarioId}.",
                    usuario.UsuarioId);

                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    "El servicio de correo no está disponible en este momento.");
            }

            return Ok(respuestaGenerica);
        }

        /* =========================================================
           LOGIN
        ========================================================= */

        [HttpPost("Login")]
        public async Task<ActionResult<UsuarioRespuestaDTO>> Login(
            [FromBody] LoginDTO request)
        {
            if (request == null)
            {
                return BadRequest(
                    "Debe enviar el correo y la contraseña.");
            }

            string correo = NormalizarCorreo(request.Correo);
            string contrasena = request.Contrasena ?? string.Empty;

            if (string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                return BadRequest(
                    "Correo y contraseña son obligatorios.");
            }

            if (!EsCorreoValido(correo))
            {
                return BadRequest(
                    "El formato del correo electrónico no es válido.");
            }

            Usuario? usuario = await _context.Usuarios
                .FirstOrDefaultAsync(usuario =>
                    usuario.Correo.ToLower() == correo);

            if (usuario == null)
            {
                return Unauthorized(
                    "El correo o la contraseña son incorrectos.");
            }

            string contrasenaHash =
                SeguridadHelper.GenerarHashSHA256(contrasena);

            if (!CompararHash(
                    usuario.ContrasenaHash,
                    contrasenaHash))
            {
                return Unauthorized(
                    "El correo o la contraseña son incorrectos.");
            }

            if (EsEstadoPendiente(usuario.EstadoCuenta))
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    "Debe verificar su correo electrónico antes de iniciar sesión.");
            }

            if (!EsCuentaActiva(usuario.EstadoCuenta))
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    $"La cuenta se encuentra en estado: " +
                    $"{usuario.EstadoCuenta}.");
            }

            usuario.UltimoAcceso = DateTime.UtcNow;

            RegistrarHistorialAcceso(usuario.UsuarioId);

            await _context.SaveChangesAsync();

            /*
             * Esta respuesta contiene UsuarioId directamente.
             * El frontend podrá guardarlo como usuario.usuarioId.
             */
            return Ok(ConvertirUsuario(usuario));
        }

        /* =========================================================
           SOLICITAR RECUPERACIÓN
        ========================================================= */

        [HttpPost("SolicitarRecuperacion")]
        public async Task<IActionResult> SolicitarRecuperacion(
            [FromBody] SolicitarRecuperacionDTO request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Correo))
            {
                return BadRequest("El correo es obligatorio.");
            }

            string correo = NormalizarCorreo(request.Correo);

            if (!EsCorreoValido(correo))
            {
                return BadRequest(
                    "El formato del correo electrónico no es válido.");
            }

            var respuestaGenerica = new
            {
                mensaje =
                    "Si existe una cuenta registrada con ese correo, " +
                    "recibirá un enlace para cambiar la contraseña."
            };

            Usuario? usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(usuario =>
                    usuario.Correo.ToLower() == correo);

            /*
             * No indicamos si el correo existe o no.
             */
            if (usuario == null)
            {
                return Ok(respuestaGenerica);
            }

            if (EsEstadoBloqueado(usuario.EstadoCuenta))
            {
                return Ok(respuestaGenerica);
            }

            string token = CrearTokenRecuperacion(usuario);

            string enlace = CrearEnlaceFrontend(
                "/restablecer-contrasena",
                token);

            bool enviado =
                await _emailService.EnviarRecuperacionAsync(
                    usuario.Correo,
                    WebUtility.HtmlEncode(usuario.NombreUsuario),
                    enlace);

            if (!enviado)
            {
                _logger.LogWarning(
                    "No se pudo enviar recuperación al usuario {UsuarioId}.",
                    usuario.UsuarioId);

                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    "El servicio de correo no está disponible en este momento.");
            }

            return Ok(respuestaGenerica);
        }

        /* =========================================================
           RESTABLECER CONTRASEÑA
        ========================================================= */

        [HttpPost("RestablecerContrasena")]
        public async Task<IActionResult> RestablecerContrasena(
            [FromBody] RestablecerContrasenaDTO request)
        {
            if (request == null)
            {
                return BadRequest(
                    "Debe enviar los datos para restablecer la contraseña.");
            }

            if (string.IsNullOrWhiteSpace(request.Token))
            {
                return BadRequest(
                    "El token de recuperación es obligatorio.");
            }

            string nuevaContrasena =
                request.NuevaContrasena ?? string.Empty;

            string confirmarContrasena =
                request.ConfirmarContrasena ?? string.Empty;

            string? errorContrasena =
                ValidarContrasena(nuevaContrasena);

            if (errorContrasena != null)
            {
                return BadRequest(errorContrasena);
            }

            if (nuevaContrasena != confirmarContrasena)
            {
                return BadRequest(
                    "Las contraseñas no coinciden.");
            }

            TokenRecuperacionPayload payload;

            try
            {
                string contenido =
                    _protectorRecuperacion.Unprotect(request.Token);

                payload =
                    JsonSerializer.Deserialize<TokenRecuperacionPayload>(
                        contenido)
                    ?? throw new InvalidOperationException(
                        "El token no contiene información válida.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Se recibió un token de recuperación inválido o vencido.");

                return BadRequest(
                    "El enlace de recuperación es inválido o ya venció.");
            }

            Usuario? usuario = await _context.Usuarios
                .FirstOrDefaultAsync(usuario =>
                    usuario.UsuarioId == payload.UsuarioId);

            if (usuario == null)
            {
                return NotFound("La cuenta ya no existe.");
            }

            if (!CorreosCoinciden(usuario.Correo, payload.Correo))
            {
                return BadRequest(
                    "El enlace no corresponde al correo de esta cuenta.");
            }

            /*
             * El token guarda una copia del hash existente cuando
             * se generó. Si la contraseña ya cambió, el token deja
             * de ser válido y no puede reutilizarse.
             */
            if (!CompararHash(
                    usuario.ContrasenaHash,
                    payload.HashAnterior))
            {
                return BadRequest(
                    "Este enlace de recuperación ya fue utilizado.");
            }

            string hashNuevo =
                SeguridadHelper.GenerarHashSHA256(nuevaContrasena);

            if (CompararHash(usuario.ContrasenaHash, hashNuevo))
            {
                return BadRequest(
                    "La nueva contraseña debe ser diferente de la anterior.");
            }

            usuario.ContrasenaHash = hashNuevo;

            /*
             * Recuperar la contraseña no verifica automáticamente
             * una cuenta pendiente.
             */
            usuario.UltimoAcceso = null;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje =
                    "La contraseña fue actualizada correctamente. " +
                    "Ya puede iniciar sesión."
            });
        }

        /* =========================================================
           CONSULTAR SESIÓN / USUARIO
        ========================================================= */

        [HttpGet("Usuario/{usuarioId:int}")]
        public async Task<ActionResult<UsuarioRespuestaDTO>> ObtenerUsuario(
            int usuarioId)
        {
            if (usuarioId <= 0)
            {
                return BadRequest(
                    "El identificador del usuario no es válido.");
            }

            Usuario? usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(usuario =>
                    usuario.UsuarioId == usuarioId);

            if (usuario == null)
            {
                return NotFound("El usuario no existe.");
            }

            return Ok(ConvertirUsuario(usuario));
        }

        /* =========================================================
           TOKENS
        ========================================================= */

        private string CrearTokenVerificacion(Usuario usuario)
        {
            var payload = new TokenVerificacionPayload
            {
                UsuarioId = usuario.UsuarioId,
                Correo = usuario.Correo
            };

            string contenido =
                JsonSerializer.Serialize(payload);

            /*
             * El enlace de verificación dura 24 horas.
             */
            return _protectorVerificacion.Protect(
                contenido,
                TimeSpan.FromHours(24));
        }

        private string CrearTokenRecuperacion(Usuario usuario)
        {
            var payload = new TokenRecuperacionPayload
            {
                UsuarioId = usuario.UsuarioId,
                Correo = usuario.Correo,
                HashAnterior = usuario.ContrasenaHash
            };

            string contenido =
                JsonSerializer.Serialize(payload);

            /*
             * El enlace de recuperación dura 15 minutos.
             */
            return _protectorRecuperacion.Protect(
                contenido,
                TimeSpan.FromMinutes(15));
        }

        private string CrearEnlaceFrontend(
            string ruta,
            string token)
        {
            string frontendUrl =
                _configuration["FrontendUrl"]
                ?? "http://localhost:8100";

            frontendUrl = frontendUrl.TrimEnd('/');

            string tokenSeguro =
                Uri.EscapeDataString(token);

            return $"{frontendUrl}{ruta}?token={tokenSeguro}";
        }

        /* =========================================================
           HISTORIAL DE ACCESO
        ========================================================= */

        private void RegistrarHistorialAcceso(int usuarioId)
        {
            string userAgent =
                Request.Headers.UserAgent.ToString();

            string dispositivo = "Desconocido";
            string sistemaOperativo = "Desconocido";

            if (Contiene(userAgent, "Android"))
            {
                dispositivo = "Android";
                sistemaOperativo = "Android";
            }
            else if (Contiene(userAgent, "iPhone") ||
                     Contiene(userAgent, "iPad"))
            {
                dispositivo = "Apple móvil";
                sistemaOperativo = "iOS";
            }
            else if (Contiene(userAgent, "Windows"))
            {
                dispositivo = "PC";
                sistemaOperativo = "Windows";
            }
            else if (Contiene(userAgent, "Macintosh") ||
                     Contiene(userAgent, "Mac OS"))
            {
                dispositivo = "Mac";
                sistemaOperativo = "macOS";
            }
            else if (Contiene(userAgent, "Linux"))
            {
                dispositivo = "PC";
                sistemaOperativo = "Linux";
            }

            string direccionIp =
                HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString()
                ?? "127.0.0.1";

            _context.HistorialAccesos.Add(
                new HistorialAcceso
                {
                    UsuarioId = usuarioId,
                    FechaIngreso = DateTime.UtcNow,
                    DireccionIp = direccionIp,
                    Dispositivo = dispositivo,
                    SistemaOperativo = sistemaOperativo
                });
        }

        /* =========================================================
           VALIDACIONES
        ========================================================= */

        private static string? ValidarRegistro(
            string nombreUsuario,
            string correo,
            string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                return
                    "Nombre de usuario, correo y contraseña son obligatorios.";
            }

            if (nombreUsuario.Length < 3 ||
                nombreUsuario.Length > 25)
            {
                return
                    "El nombre de usuario debe tener entre 3 y 25 caracteres.";
            }

            if (!Regex.IsMatch(
                    nombreUsuario,
                    @"^[a-zA-ZÀ-ÿ0-9_.\- ]+$"))
            {
                return
                    "El nombre de usuario contiene caracteres no permitidos.";
            }

            if (!EsCorreoValido(correo))
            {
                return
                    "El formato del correo electrónico no es válido.";
            }

            return ValidarContrasena(contrasena);
        }

        private static string? ValidarContrasena(
            string contrasena)
        {
            if (string.IsNullOrWhiteSpace(contrasena))
            {
                return "La contraseña es obligatoria.";
            }

            if (contrasena.Length < 8)
            {
                return
                    "La contraseña debe tener al menos 8 caracteres.";
            }

            if (contrasena.Length > 100)
            {
                return
                    "La contraseña no puede superar los 100 caracteres.";
            }

            if (!contrasena.Any(char.IsUpper))
            {
                return
                    "La contraseña debe contener al menos una letra mayúscula.";
            }

            if (!contrasena.Any(char.IsLower))
            {
                return
                    "La contraseña debe contener al menos una letra minúscula.";
            }

            if (!contrasena.Any(char.IsDigit))
            {
                return
                    "La contraseña debe contener al menos un número.";
            }

            if (!contrasena.Any(caracter =>
                    !char.IsLetterOrDigit(caracter)))
            {
                return
                    "La contraseña debe contener al menos un símbolo.";
            }

            return null;
        }

        private static bool EsCorreoValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo) ||
                correo.Length > 254)
            {
                return false;
            }

            try
            {
                var direccion = new MailAddress(correo);

                return string.Equals(
                    direccion.Address,
                    correo,
                    StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        /* =========================================================
           ESTADOS
        ========================================================= */

        private static bool EsCuentaActiva(string? estado)
        {
            string valor = NormalizarTexto(estado);

            return valor == "activo" ||
                   valor == "activa" ||
                   valor == "active" ||
                   valor == "habilitado" ||
                   valor == "habilitada";
        }

        private static bool EsEstadoPendiente(string? estado)
        {
            string valor = NormalizarTexto(estado);

            return valor.Contains("pendiente") ||
                   valor.Contains("verificacion") ||
                   valor.Contains("verificar");
        }

        private static bool EsEstadoBloqueado(string? estado)
        {
            string valor = NormalizarTexto(estado);

            return valor == NormalizarTexto(EstadoBloqueado) ||
                   valor.Contains("bloquead") ||
                   valor.Contains("suspendid");
        }

        /* =========================================================
           UTILIDADES
        ========================================================= */

        private static UsuarioRespuestaDTO ConvertirUsuario(
            Usuario usuario)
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

        private static string NormalizarCorreo(string? correo)
        {
            return (correo ?? string.Empty)
                .Trim()
                .ToLowerInvariant();
        }

        private static string LimpiarNombreUsuario(
            string? nombreUsuario)
        {
            return Regex.Replace(
                (nombreUsuario ?? string.Empty).Trim(),
                @"\s+",
                " ");
        }

        private static string? LimpiarFotoPerfil(
            string? fotoPerfil)
        {
            if (string.IsNullOrWhiteSpace(fotoPerfil))
            {
                return null;
            }

            return fotoPerfil.Trim();
        }

        private static bool CorreosCoinciden(
            string primerCorreo,
            string segundoCorreo)
        {
            return string.Equals(
                NormalizarCorreo(primerCorreo),
                NormalizarCorreo(segundoCorreo),
                StringComparison.Ordinal);
        }

        private static bool CompararHash(
            string primerHash,
            string segundoHash)
        {
            return string.Equals(
                primerHash,
                segundoHash,
                StringComparison.OrdinalIgnoreCase);
        }

        private static bool Contiene(
            string texto,
            string valor)
        {
            return texto.Contains(
                valor,
                StringComparison.OrdinalIgnoreCase);
        }

        private static string NormalizarTexto(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            string normalizado =
                texto.Trim()
                    .ToLowerInvariant()
                    .Normalize(
                        System.Text.NormalizationForm.FormD);

            return new string(
                normalizado
                    .Where(caracter =>
                        System.Globalization.CharUnicodeInfo
                            .GetUnicodeCategory(caracter)
                        != System.Globalization.UnicodeCategory
                            .NonSpacingMark)
                    .ToArray());
        }

        /* =========================================================
           PAYLOADS INTERNOS
        ========================================================= */

        private sealed class TokenVerificacionPayload
        {
            public int UsuarioId { get; set; }

            public string Correo { get; set; } =
                string.Empty;
        }

        private sealed class TokenRecuperacionPayload
        {
            public int UsuarioId { get; set; }

            public string Correo { get; set; } =
                string.Empty;

            public string HashAnterior { get; set; } =
                string.Empty;
        }
    }

    /* =============================================================
       DTO PARA SOLICITAR RECUPERACIÓN
    ============================================================= */

    public class SolicitarRecuperacionDTO
    {
        public string Correo { get; set; } =
            string.Empty;
    }

    /* =============================================================
       DTO PARA RESTABLECER CONTRASEÑA
    ============================================================= */

    public class RestablecerContrasenaDTO
    {
        public string Token { get; set; } =
            string.Empty;

        public string NuevaContrasena { get; set; } =
            string.Empty;

        public string ConfirmarContrasena { get; set; } =
            string.Empty;
    }

    /* =============================================================
       DTO PARA REENVIAR VERIFICACIÓN
    ============================================================= */

    public class ReenviarVerificacionDTO
    {
        public string Correo { get; set; } =
            string.Empty;
    }
}