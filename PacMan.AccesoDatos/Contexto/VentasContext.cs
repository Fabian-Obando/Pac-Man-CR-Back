using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PacMan.Dominio.Entidades;

namespace PacMan.AccesoDatos.Contexto;

public partial class VentasContext : DbContext
{
    public VentasContext()
    {
    }

    public VentasContext(DbContextOptions<VentasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Amigo> Amigos { get; set; }

    public virtual DbSet<ConfiguracionUsuario> ConfiguracionUsuarios { get; set; }

    public virtual DbSet<Dificultade> Dificultades { get; set; }

    public virtual DbSet<EstadisticasJugador> EstadisticasJugadors { get; set; }

    public virtual DbSet<EventosJuego> EventosJuegos { get; set; }

    public virtual DbSet<FrutasEspeciale> FrutasEspeciales { get; set; }

    public virtual DbSet<HistorialAcceso> HistorialAccesos { get; set; }

    public virtual DbSet<HistorialFruta> HistorialFrutas { get; set; }

    public virtual DbSet<InventarioJugador> InventarioJugadors { get; set; }

    public virtual DbSet<ListaEspera> ListaEsperas { get; set; }

    public virtual DbSet<Logro> Logros { get; set; }

    public virtual DbSet<Mapa> Mapas { get; set; }

    public virtual DbSet<Notificacione> Notificaciones { get; set; }

    public virtual DbSet<ParticipantesPartidum> ParticipantesPartida { get; set; }

    public virtual DbSet<Partida> Partidas { get; set; }

    public virtual DbSet<PoderesActivo> PoderesActivos { get; set; }

    public virtual DbSet<RankingGlobal> RankingGlobals { get; set; }

    public virtual DbSet<Recompensa> Recompensas { get; set; }

    public virtual DbSet<ReportesJugador> ReportesJugadors { get; set; }

    public virtual DbSet<ResultadoPartidum> ResultadoPartida { get; set; }

    public virtual DbSet<RolesJuego> RolesJuegos { get; set; }

    public virtual DbSet<Sala> Salas { get; set; }

    public virtual DbSet<Skin> Skins { get; set; }

    public virtual DbSet<TransaccionesOro> TransaccionesOros { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<UsuarioEvento> UsuarioEventos { get; set; }

    public virtual DbSet<UsuarioLogro> UsuarioLogros { get; set; }

    public virtual DbSet<UsuarioRecompensa> UsuarioRecompensas { get; set; }

    public virtual DbSet<UsuarioSkin> UsuarioSkins { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // La conexión se configura desde PacMan.API/appsettings.json
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Amigo>(entity =>
        {
            entity.HasKey(e => e.AmigoId).HasName("PK__Amigos__7338A9678F4599F9");

            entity.Property(e => e.AmigoId).HasColumnName("AmigoID");
            entity.Property(e => e.EstadoAmistad)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.FechaAgregado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UsuarioAmigoId).HasColumnName("UsuarioAmigoID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.UsuarioAmigo).WithMany(p => p.AmigoUsuarioAmigos)
                .HasForeignKey(d => d.UsuarioAmigoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Amigos_UsuarioAmigo");

            entity.HasOne(d => d.Usuario).WithMany(p => p.AmigoUsuarios)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Amigos_Usuario");
        });

        modelBuilder.Entity<ConfiguracionUsuario>(entity =>
        {
            entity.HasKey(e => e.ConfiguracionId).HasName("PK__Configur__9B95E056EB2644A0");

            entity.ToTable("ConfiguracionUsuario");

            entity.HasIndex(e => e.UsuarioId, "UQ__Configur__2B3DE7995D5A6B8A").IsUnique();

            entity.Property(e => e.ConfiguracionId).HasColumnName("ConfiguracionID");
            entity.Property(e => e.Idioma)
                .HasMaxLength(30)
                .HasDefaultValue("Español");
            entity.Property(e => e.Notificaciones).HasDefaultValue(true);
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");
            entity.Property(e => e.VolumenEfectos).HasDefaultValue(50);
            entity.Property(e => e.VolumenMusica).HasDefaultValue(50);

            entity.HasOne(d => d.Usuario).WithOne(p => p.ConfiguracionUsuario)
                .HasForeignKey<ConfiguracionUsuario>(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConfiguracionUsuario_Usuario");
        });

        modelBuilder.Entity<Dificultade>(entity =>
        {
            entity.HasKey(e => e.DificultadId).HasName("PK__Dificult__64A2CAEB84BCBC17");

            entity.HasIndex(e => e.NombreDificultad, "UQ__Dificult__1A3F29899739215A").IsUnique();

            entity.Property(e => e.DificultadId).HasColumnName("DificultadID");
            entity.Property(e => e.MultiplicadorOro)
                .HasDefaultValue(1.00m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.NombreDificultad).HasMaxLength(30);
            entity.Property(e => e.VelocidadBots).HasDefaultValue(1);
        });

        modelBuilder.Entity<EstadisticasJugador>(entity =>
        {
            entity.HasKey(e => e.EstadisticaId).HasName("PK__Estadist__5E78B5ECE8220D8C");

            entity.ToTable("EstadisticasJugador");

            entity.HasIndex(e => e.UsuarioId, "UQ__Estadist__2B3DE7992F51EF2B").IsUnique();

            entity.Property(e => e.EstadisticaId).HasColumnName("EstadisticaID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Usuario).WithOne(p => p.EstadisticasJugador)
                .HasForeignKey<EstadisticasJugador>(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EstadisticasJugador_Usuario");
        });

        modelBuilder.Entity<EventosJuego>(entity =>
        {
            entity.HasKey(e => e.EventoId).HasName("PK__EventosJ__1EEB5901E22C3EEF");

            entity.ToTable("EventosJuego");

            entity.Property(e => e.EventoId).HasColumnName("EventoID");
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.MultiplicadorOro)
                .HasDefaultValue(1.00m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.NombreEvento).HasMaxLength(100);
        });

        modelBuilder.Entity<FrutasEspeciale>(entity =>
        {
            entity.HasKey(e => e.FrutaId).HasName("PK__FrutasEs__E03DB92953A711E4");

            entity.HasIndex(e => e.NombreFruta, "UQ__FrutasEs__64FA92667E81CC03").IsUnique();

            entity.Property(e => e.FrutaId).HasColumnName("FrutaID");
            entity.Property(e => e.NombreFruta).HasMaxLength(50);
            entity.Property(e => e.TipoEfecto).HasMaxLength(50);
        });

        modelBuilder.Entity<HistorialAcceso>(entity =>
        {
            entity.HasKey(e => e.AccesoId).HasName("PK__Historia__66CA1179849FCCCC");

            entity.ToTable("HistorialAcceso");

            entity.Property(e => e.AccesoId).HasColumnName("AccesoID");
            entity.Property(e => e.DireccionIp)
                .HasMaxLength(50)
                .HasColumnName("DireccionIP");
            entity.Property(e => e.Dispositivo).HasMaxLength(100);
            entity.Property(e => e.FechaIngreso)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SistemaOperativo).HasMaxLength(100);
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.HistorialAccesos)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialAcceso_Usuario");
        });

        modelBuilder.Entity<HistorialFruta>(entity =>
        {
            entity.HasKey(e => e.HistorialFrutaId).HasName("PK__Historia__969C04213A7CEB17");

            entity.Property(e => e.HistorialFrutaId).HasColumnName("HistorialFrutaID");
            entity.Property(e => e.FechaConsumo)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FrutaId).HasColumnName("FrutaID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Fruta).WithMany(p => p.HistorialFruta)
                .HasForeignKey(d => d.FrutaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialFrutas_Fruta");

            entity.HasOne(d => d.Usuario).WithMany(p => p.HistorialFruta)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialFrutas_Usuario");
        });

        modelBuilder.Entity<InventarioJugador>(entity =>
        {
            entity.HasKey(e => e.InventarioId).HasName("PK__Inventar__FB8A24B750DEF607");

            entity.ToTable("InventarioJugador");

            entity.Property(e => e.InventarioId).HasColumnName("InventarioID");
            entity.Property(e => e.Cantidad).HasDefaultValue(1);
            entity.Property(e => e.FechaObtencion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreObjeto).HasMaxLength(100);
            entity.Property(e => e.TipoObjeto).HasMaxLength(50);
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.InventarioJugadors)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventario_Usuario");
        });

        modelBuilder.Entity<ListaEspera>(entity =>
        {
            entity.HasKey(e => e.EsperaId).HasName("PK__ListaEsp__F5D2006389D03BE3");

            entity.ToTable("ListaEspera");

            entity.Property(e => e.EsperaId).HasColumnName("EsperaID");
            entity.Property(e => e.EstadoEspera)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.FechaIngreso)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.ListaEsperas)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ListaEspera_Usuario");
        });

        modelBuilder.Entity<Logro>(entity =>
        {
            entity.HasKey(e => e.LogroId).HasName("PK__Logros__A54B4F20D87C533B");

            entity.HasIndex(e => e.NombreLogro, "UQ__Logros__EAFF81E733968024").IsUnique();

            entity.Property(e => e.LogroId).HasColumnName("LogroID");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.NombreLogro).HasMaxLength(100);
        });

        modelBuilder.Entity<Mapa>(entity =>
        {
            entity.HasKey(e => e.MapaId).HasName("PK__Mapas__BCFA6E9BDA0A158D");

            entity.HasIndex(e => e.NombreMapa, "UQ__Mapas__A5818CC94A501855").IsUnique();

            entity.Property(e => e.MapaId).HasColumnName("MapaID");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.NivelComplejidad).HasDefaultValue(1);
            entity.Property(e => e.NombreMapa).HasMaxLength(50);
        });

        modelBuilder.Entity<Notificacione>(entity =>
        {
            entity.HasKey(e => e.NotificacionId).HasName("PK__Notifica__BCC120C4277C3C02");

            entity.Property(e => e.NotificacionId).HasColumnName("NotificacionID");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Mensaje).HasMaxLength(300);
            entity.Property(e => e.Titulo).HasMaxLength(100);
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Notificaciones)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notificaciones_Usuario");
        });

        modelBuilder.Entity<ParticipantesPartidum>(entity =>
        {
            entity.HasKey(e => e.ParticipanteId).HasName("PK__Particip__E6DEAC3FBC722504");

            entity.Property(e => e.ParticipanteId).HasColumnName("ParticipanteID");
            entity.Property(e => e.EstadoJugador)
                .HasMaxLength(20)
                .HasDefaultValue("Activo");
            entity.Property(e => e.PartidaId).HasColumnName("PartidaID");
            entity.Property(e => e.RolId).HasColumnName("RolID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Partida).WithMany(p => p.ParticipantesPartida)
                .HasForeignKey(d => d.PartidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Participante_Partida");

            entity.HasOne(d => d.Rol).WithMany(p => p.ParticipantesPartida)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Participante_Rol");

            entity.HasOne(d => d.Usuario).WithMany(p => p.ParticipantesPartida)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_Participante_Usuario");
        });

        modelBuilder.Entity<Partida>(entity =>
        {
            entity.HasKey(e => e.PartidaId).HasName("PK__Partidas__E63E1FC3E576066B");

            entity.Property(e => e.PartidaId).HasColumnName("PartidaID");
            entity.Property(e => e.DificultadId).HasColumnName("DificultadID");
            entity.Property(e => e.EstadoPartida)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.GanadorId).HasColumnName("GanadorID");
            entity.Property(e => e.MapaId).HasColumnName("MapaID");
            entity.Property(e => e.SalaId).HasColumnName("SalaID");

            entity.HasOne(d => d.Dificultad).WithMany(p => p.Partida)
                .HasForeignKey(d => d.DificultadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Partidas_Dificultad");

            entity.HasOne(d => d.Ganador).WithMany(p => p.Partida)
                .HasForeignKey(d => d.GanadorId)
                .HasConstraintName("FK_Partidas_Ganador");

            entity.HasOne(d => d.Mapa).WithMany(p => p.Partida)
                .HasForeignKey(d => d.MapaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Partidas_Mapa");

            entity.HasOne(d => d.Sala).WithMany(p => p.Partida)
                .HasForeignKey(d => d.SalaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Partidas_Sala");
        });

        modelBuilder.Entity<PoderesActivo>(entity =>
        {
            entity.HasKey(e => e.PoderActivoId).HasName("PK__PoderesA__2799725ABFD7832F");

            entity.Property(e => e.PoderActivoId).HasColumnName("PoderActivoID");
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaFin).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FrutaId).HasColumnName("FrutaID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Fruta).WithMany(p => p.PoderesActivos)
                .HasForeignKey(d => d.FrutaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PoderesActivos_Fruta");

            entity.HasOne(d => d.Usuario).WithMany(p => p.PoderesActivos)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PoderesActivos_Usuario");
        });

        modelBuilder.Entity<RankingGlobal>(entity =>
        {
            entity.HasKey(e => e.RankingId).HasName("PK__RankingG__018A6AF97F8A3D7C");

            entity.ToTable("RankingGlobal");

            entity.Property(e => e.RankingId).HasColumnName("RankingID");
            entity.Property(e => e.FechaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.RankingGlobals)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RankingGlobal_Usuario");
        });

        modelBuilder.Entity<Recompensa>(entity =>
        {
            entity.HasKey(e => e.RecompensaId).HasName("PK__Recompen__3516843D21383557");

            entity.Property(e => e.RecompensaId).HasColumnName("RecompensaID");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<ReportesJugador>(entity =>
        {
            entity.HasKey(e => e.ReporteId).HasName("PK__Reportes__0B29EA4EC1CB3F62");

            entity.ToTable("ReportesJugador");

            entity.Property(e => e.ReporteId).HasColumnName("ReporteID");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.FechaReporte)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Motivo).HasMaxLength(300);
            entity.Property(e => e.UsuarioReportaId).HasColumnName("UsuarioReportaID");
            entity.Property(e => e.UsuarioReportadoId).HasColumnName("UsuarioReportadoID");

            entity.HasOne(d => d.UsuarioReporta).WithMany(p => p.ReportesJugadorUsuarioReporta)
                .HasForeignKey(d => d.UsuarioReportaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportesJugador_Reporta");

            entity.HasOne(d => d.UsuarioReportado).WithMany(p => p.ReportesJugadorUsuarioReportados)
                .HasForeignKey(d => d.UsuarioReportadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportesJugador_Reportado");
        });

        modelBuilder.Entity<ResultadoPartidum>(entity =>
        {
            entity.HasKey(e => e.ResultadoId).HasName("PK__Resultad__7904DD41173D4400");

            entity.Property(e => e.ResultadoId).HasColumnName("ResultadoID");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PartidaId).HasColumnName("PartidaID");
            entity.Property(e => e.RolId).HasColumnName("RolID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Partida).WithMany(p => p.ResultadoPartida)
                .HasForeignKey(d => d.PartidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ResultadoPartida_Partida");

            entity.HasOne(d => d.Rol).WithMany(p => p.ResultadoPartida)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ResultadoPartida_Rol");

            entity.HasOne(d => d.Usuario).WithMany(p => p.ResultadoPartida)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ResultadoPartida_Usuario");
        });

        modelBuilder.Entity<RolesJuego>(entity =>
        {
            entity.HasKey(e => e.RolId).HasName("PK__RolesJue__F92302D1A42A9997");

            entity.ToTable("RolesJuego");

            entity.HasIndex(e => e.NombreRol, "UQ__RolesJue__4F0B537F548B2C98").IsUnique();

            entity.Property(e => e.RolId).HasColumnName("RolID");
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.NombreRol).HasMaxLength(30);
        });

        modelBuilder.Entity<Sala>(entity =>
        {
            entity.HasKey(e => e.SalaId).HasName("PK__Salas__0428485A2ABD52F2");

            entity.HasIndex(e => e.CodigoSala, "UQ__Salas__44BC6388F0C5461D").IsUnique();

            entity.Property(e => e.SalaId).HasColumnName("SalaID");
            entity.Property(e => e.CodigoSala).HasMaxLength(20);
            entity.Property(e => e.EstadoSala)
                .HasMaxLength(20)
                .HasDefaultValue("Esperando");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.JugadorCreadorId).HasColumnName("JugadorCreadorID");
            entity.Property(e => e.MaxJugadores).HasDefaultValue(4);

            entity.HasOne(d => d.JugadorCreador).WithMany(p => p.Salas)
                .HasForeignKey(d => d.JugadorCreadorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Salas_Usuario");
        });

        modelBuilder.Entity<Skin>(entity =>
        {
            entity.HasKey(e => e.SkinId).HasName("PK__Skins__9A70C32B7492C63E");

            entity.HasIndex(e => e.NombreSkin, "UQ__Skins__2B841978D1CE77E3").IsUnique();

            entity.Property(e => e.SkinId).HasColumnName("SkinID");
            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.NombreSkin).HasMaxLength(100);
            entity.Property(e => e.TipoPersonaje).HasMaxLength(30);
        });

        modelBuilder.Entity<TransaccionesOro>(entity =>
        {
            entity.HasKey(e => e.TransaccionId).HasName("PK__Transacc__86A849DEA27AF997");

            entity.ToTable("TransaccionesOro");

            entity.Property(e => e.TransaccionId).HasColumnName("TransaccionID");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.FechaMovimiento)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TipoMovimiento).HasMaxLength(50);
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.TransaccionesOros)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TransaccionesOro_Usuario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("PK__Usuarios__2B3DE7983AD833F2");

            entity.HasIndex(e => e.Correo, "UQ__Usuarios__60695A1942B62235").IsUnique();

            entity.HasIndex(e => e.NombreUsuario, "UQ__Usuarios__6B0F5AE0C25F815D").IsUnique();

            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");
            entity.Property(e => e.ContrasenaHash).HasMaxLength(255);
            entity.Property(e => e.Correo).HasMaxLength(100);
            entity.Property(e => e.EstadoCuenta)
                .HasMaxLength(20)
                .HasDefaultValue("Activo");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FotoPerfil).HasMaxLength(255);
            entity.Property(e => e.Nivel).HasDefaultValue(1);
            entity.Property(e => e.NombreUsuario).HasMaxLength(50);
            entity.Property(e => e.UltimoAcceso).HasColumnType("datetime");
        });

        modelBuilder.Entity<UsuarioEvento>(entity =>
        {
            entity.HasKey(e => e.UsuarioEventoId).HasName("PK__UsuarioE__77E001D0CB9B616F");

            entity.Property(e => e.UsuarioEventoId).HasColumnName("UsuarioEventoID");
            entity.Property(e => e.EventoId).HasColumnName("EventoID");
            entity.Property(e => e.FechaParticipacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Evento).WithMany(p => p.UsuarioEventos)
                .HasForeignKey(d => d.EventoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioEventos_Evento");

            entity.HasOne(d => d.Usuario).WithMany(p => p.UsuarioEventos)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioEventos_Usuario");
        });

        modelBuilder.Entity<UsuarioLogro>(entity =>
        {
            entity.HasKey(e => e.UsuarioLogroId).HasName("PK__UsuarioL__4575C9A8A9B7EA8F");

            entity.Property(e => e.UsuarioLogroId).HasColumnName("UsuarioLogroID");
            entity.Property(e => e.FechaDesbloqueo)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LogroId).HasColumnName("LogroID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Logro).WithMany(p => p.UsuarioLogros)
                .HasForeignKey(d => d.LogroId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioLogros_Logro");

            entity.HasOne(d => d.Usuario).WithMany(p => p.UsuarioLogros)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioLogros_Usuario");
        });

        modelBuilder.Entity<UsuarioRecompensa>(entity =>
        {
            entity.HasKey(e => e.UsuarioRecompensaId).HasName("PK__UsuarioR__B7125FC407A9F68A");

            entity.Property(e => e.UsuarioRecompensaId).HasColumnName("UsuarioRecompensaID");
            entity.Property(e => e.FechaObtencion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RecompensaId).HasColumnName("RecompensaID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Recompensa).WithMany(p => p.UsuarioRecompensas)
                .HasForeignKey(d => d.RecompensaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioRecompensas_Recompensa");

            entity.HasOne(d => d.Usuario).WithMany(p => p.UsuarioRecompensas)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioRecompensas_Usuario");
        });

        modelBuilder.Entity<UsuarioSkin>(entity =>
        {
            entity.HasKey(e => e.UsuarioSkinId).HasName("PK__UsuarioS__1F415466C877CCAD");

            entity.Property(e => e.UsuarioSkinId).HasColumnName("UsuarioSkinID");
            entity.Property(e => e.FechaObtencion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SkinId).HasColumnName("SkinID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Skin).WithMany(p => p.UsuarioSkins)
                .HasForeignKey(d => d.SkinId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioSkins_Skin");

            entity.HasOne(d => d.Usuario).WithMany(p => p.UsuarioSkins)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioSkins_Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
