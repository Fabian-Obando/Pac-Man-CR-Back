using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class UsuarioEventoLN : IUsuarioEventoLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public UsuarioEventoLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TUsuarioEvento>> Listar()
        {
            try
            {
                var datos = _context.Set<UsuarioEvento>().AsNoTracking().ToList();
                return new Respuesta<List<TUsuarioEvento>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TUsuarioEvento>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TUsuarioEvento>> { Estado = false, Mensaje = ex.Message, Datos = new List<TUsuarioEvento>() };
            }
        }

        public Respuesta<TUsuarioEvento> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<UsuarioEvento>().Find(id);
                if (dato == null) return new Respuesta<TUsuarioEvento> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TUsuarioEvento> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TUsuarioEvento>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TUsuarioEvento> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TUsuarioEvento entidad)
        {
            try
            {
                var dato = _mapper.Map<UsuarioEvento>(entidad);
                _context.Set<UsuarioEvento>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TUsuarioEvento entidad)
        {
            try
            {
                var dato = _context.Set<UsuarioEvento>().Find(entidad.UsuarioEventoId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<UsuarioEvento>(entidad);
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
                var dato = _context.Set<UsuarioEvento>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<UsuarioEvento>().Remove(dato);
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
