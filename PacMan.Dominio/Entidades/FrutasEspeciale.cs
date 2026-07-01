using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class FrutasEspeciale
{
    public int FrutaId { get; set; }

    public string NombreFruta { get; set; } = null!;

    public string TipoEfecto { get; set; } = null!;

    public int ValorEfecto { get; set; }

    public int DuracionSegundos { get; set; }

    public virtual ICollection<HistorialFruta> HistorialFruta { get; set; } = new List<HistorialFruta>();

    public virtual ICollection<PoderesActivo> PoderesActivos { get; set; } = new List<PoderesActivo>();
}
