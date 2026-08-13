using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.Email;
using PacMan.API.Email.PacMan.API.Email;
using PacMan.Dominio.DTO;
using PacMan.Dominio.InterfacesLN;
using PacMan.LogicaNegocio.Implementaciones;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// PROTECCIÓN DE DATOS
// ============================================================

builder.Services.AddDataProtection();


// ============================================================
// CONTROLADORES + JSON
// ============================================================

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;

        options.JsonSerializerOptions.WriteIndented = true;
    });


// ============================================================
// CORS
//
// Permite:
// - Angular
// - Ionic Serve
// - Otra PC en la LAN
// - Capacitor Android
// - Capacitor iOS
// ============================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("PacManCors", policy =>
    {
        policy
            .WithOrigins(

                // Angular / Ionic en la computadora
                "http://localhost:4200",
                "http://localhost:8100",
                "http://localhost:8101",

                // Loopback
                "http://127.0.0.1:4200",
                "http://127.0.0.1:8100",
                "http://127.0.0.1:8101",

                // Front visible desde otros dispositivos
                "http://192.168.1.16:4200",
                "http://192.168.1.16:8100",
                "http://192.168.1.16:8101",

                // =================================================
                // CAPACITOR
                // =================================================

                // Android Capacitor
                "http://localhost",

                // Algunas configuraciones de Capacitor / Ionic
                "capacitor://localhost",
                "ionic://localhost"

            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


// ============================================================
// SWAGGER
// ============================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();


// ============================================================
// AUTOMAPPER
// ============================================================

builder.Services.AddAutoMapper(
    typeof(AutoMapperProfile)
);


// ============================================================
// BASE DE DATOS
// ============================================================

builder.Services.AddDbContext<VentasContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "PacManConnection"
        )
    );
});


// ============================================================
// CONFIGURACIÓN DEL SERVICIO DE CORREOS
// ============================================================

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection(
        "EmailSettings"
    )
);

builder.Services.AddScoped<
    IEmailService,
    EmailService
>();


// ============================================================
// LÓGICA DE NEGOCIO
// ============================================================

builder.Services.AddScoped<
    IAmigoLN,
    AmigoLN
>();

builder.Services.AddScoped<
    IConfiguracionUsuarioLN,
    ConfiguracionUsuarioLN
>();

builder.Services.AddScoped<
    IDificultadeLN,
    DificultadeLN
>();

builder.Services.AddScoped<
    IEstadisticasJugadorLN,
    EstadisticasJugadorLN
>();

builder.Services.AddScoped<
    IEventosJuegoLN,
    EventosJuegoLN
>();

builder.Services.AddScoped<
    IFrutasEspecialeLN,
    FrutasEspecialeLN
>();

builder.Services.AddScoped<
    IHistorialAccesoLN,
    HistorialAccesoLN
>();

builder.Services.AddScoped<
    IHistorialFrutaLN,
    HistorialFrutaLN
>();

builder.Services.AddScoped<
    IInventarioJugadorLN,
    InventarioJugadorLN
>();

builder.Services.AddScoped<
    IListaEsperaLN,
    ListaEsperaLN
>();

builder.Services.AddScoped<
    ILogroLN,
    LogroLN
>();

builder.Services.AddScoped<
    IMapaLN,
    MapaLN
>();

builder.Services.AddScoped<
    INotificacioneLN,
    NotificacioneLN
>();

builder.Services.AddScoped<
    IParticipantesPartidumLN,
    ParticipantesPartidumLN
>();

builder.Services.AddScoped<
    IPartidaLN,
    PartidaLN
>();

builder.Services.AddScoped<
    IPoderesActivoLN,
    PoderesActivoLN
>();

builder.Services.AddScoped<
    IRankingGlobalLN,
    RankingGlobalLN
>();

builder.Services.AddScoped<
    IRecompensaLN,
    RecompensaLN
>();

builder.Services.AddScoped<
    IReportesJugadorLN,
    ReportesJugadorLN
>();

builder.Services.AddScoped<
    IResultadoPartidumLN,
    ResultadoPartidumLN
>();

builder.Services.AddScoped<
    IRolesJuegoLN,
    RolesJuegoLN
>();

builder.Services.AddScoped<
    ISalaLN,
    SalaLN
>();

builder.Services.AddScoped<
    ISkinLN,
    SkinLN
>();

builder.Services.AddScoped<
    ITransaccionesOroLN,
    TransaccionesOroLN
>();

builder.Services.AddScoped<
    IUsuarioLN,
    UsuarioLN
>();

builder.Services.AddScoped<
    IUsuarioEventoLN,
    UsuarioEventoLN
>();

builder.Services.AddScoped<
    IUsuarioLogroLN,
    UsuarioLogroLN
>();

builder.Services.AddScoped<
    IUsuarioRecompensaLN,
    UsuarioRecompensaLN
>();

builder.Services.AddScoped<
    IUsuarioSkinLN,
    UsuarioSkinLN
>();


// ============================================================
// CREAR APLICACIÓN
// ============================================================

var app = builder.Build();


// ============================================================
// SWAGGER
// ============================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}


// ============================================================
// PIPELINE HTTP
// ============================================================

app.UseRouting();


// ============================================================
// CORS
//
// Debe ejecutarse después de UseRouting
// y antes de Authorization / MapControllers.
// ============================================================

app.UseCors(
    "PacManCors"
);


// ============================================================
// AUTORIZACIÓN
// ============================================================

app.UseAuthorization();


// ============================================================
// CONTROLADORES
// ============================================================

app.MapControllers();


// ============================================================
// INICIAR API
// ============================================================

app.Run();