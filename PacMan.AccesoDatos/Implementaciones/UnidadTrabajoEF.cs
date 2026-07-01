using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.InterfacesAD;
using System;
using System.Collections.Generic;
using System.Text;
using PacMan.Dominio.InterfacesAD;

namespace PacMan.AccesoDatos.Implementaciones
{
    public class UnidadTrabajoEF : IUnidadTrabajoEF
    {
        private readonly VentasContext _context;

        public UnidadTrabajoEF(VentasContext context)
        {
            _context = context;
        }

        public int Guardar()
        {
            return _context.SaveChanges();
        }
    }
}