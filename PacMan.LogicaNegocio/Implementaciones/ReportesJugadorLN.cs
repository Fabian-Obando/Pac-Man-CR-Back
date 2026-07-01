using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class ReportesJugadorLN : IReportesJugadorLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public ReportesJugadorLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TReportesJugador>> Listar()
        {
            try
            {
                var datos = _context.Set<ReportesJugador>().AsNoTracking().ToList();
                return new Respuesta<List<TReportesJugador>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TReportesJugador>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TReportesJugador>> { Estado = false, Mensaje = ex.Message, Datos = new List<TReportesJugador>() };
            }
        }

        public Respuesta<TReportesJugador> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<ReportesJugador>().Find(id);
                if (dato == null) return new Respuesta<TReportesJugador> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TReportesJugador> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TReportesJugador>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TReportesJugador> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TReportesJugador entidad)
        {
            try
            {
                var dato = _mapper.Map<ReportesJugador>(entidad);
                _context.Set<ReportesJugador>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TReportesJugador entidad)
        {
            try
            {
                var dato = _context.Set<ReportesJugador>().Find(entidad.ReporteId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<ReportesJugador>(entidad);
                _context.Entry(dato).CurrentValues.SetValues(actualizado);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro modificado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Eliminar(int id)
        {
            try
            {
                var dato = _context.Set<ReportesJugador>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<ReportesJugador>().Remove(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro eliminado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }
    }
}
