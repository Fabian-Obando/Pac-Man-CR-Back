using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class ReportesJugador
{
    public int ReporteId { get; set; }

    public int UsuarioReportadoId { get; set; }

    public int UsuarioReportaId { get; set; }

    public string Motivo { get; set; } = null!;

    public DateTime FechaReporte { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Usuario UsuarioReporta { get; set; } = null!;

    public virtual Usuario UsuarioReportado { get; set; } = null!;
}
