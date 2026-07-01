using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class LogroLN : ILogroLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public LogroLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TLogro>> Listar()
        {
            try
            {
                var datos = _context.Set<Logro>().AsNoTracking().ToList();
                return new Respuesta<List<TLogro>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TLogro>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TLogro>> { Estado = false, Mensaje = ex.Message, Datos = new List<TLogro>() };
            }
        }

        public Respuesta<TLogro> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<Logro>().Find(id);
                if (dato == null) return new Respuesta<TLogro> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TLogro> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TLogro>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TLogro> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TLogro entidad)
        {
            try
            {
                var dato = _mapper.Map<Logro>(entidad);
                _context.Set<Logro>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TLogro entidad)
        {
            try
            {
                var dato = _context.Set<Logro>().Find(entidad.LogroId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<Logro>(entidad);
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
                var dato = _context.Set<Logro>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<Logro>().Remove(dato);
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
