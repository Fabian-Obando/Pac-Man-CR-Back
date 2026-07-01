using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class SalaLN : ISalaLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public SalaLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TSala>> Listar()
        {
            try
            {
                var datos = _context.Set<Sala>().AsNoTracking().ToList();
                return new Respuesta<List<TSala>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TSala>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TSala>> { Estado = false, Mensaje = ex.Message, Datos = new List<TSala>() };
            }
        }

        public Respuesta<TSala> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<Sala>().Find(id);
                if (dato == null) return new Respuesta<TSala> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TSala> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TSala>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TSala> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TSala entidad)
        {
            try
            {
                var dato = _mapper.Map<Sala>(entidad);
                _context.Set<Sala>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TSala entidad)
        {
            try
            {
                var dato = _context.Set<Sala>().Find(entidad.SalaId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<Sala>(entidad);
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
                var dato = _context.Set<Sala>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<Sala>().Remove(dato);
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
