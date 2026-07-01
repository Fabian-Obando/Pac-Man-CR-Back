using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class UsuarioLN : IUsuarioLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public UsuarioLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TUsuario>> Listar()
        {
            try
            {
                var datos = _context.Set<Usuario>().AsNoTracking().ToList();
                return new Respuesta<List<TUsuario>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TUsuario>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TUsuario>> { Estado = false, Mensaje = ex.Message, Datos = new List<TUsuario>() };
            }
        }

        public Respuesta<TUsuario> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<Usuario>().Find(id);
                if (dato == null) return new Respuesta<TUsuario> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TUsuario> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TUsuario>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TUsuario> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TUsuario entidad)
        {
            try
            {
                var dato = _mapper.Map<Usuario>(entidad);
                _context.Set<Usuario>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TUsuario entidad)
        {
            try
            {
                var dato = _context.Set<Usuario>().Find(entidad.UsuarioId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<Usuario>(entidad);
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
                var dato = _context.Set<Usuario>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<Usuario>().Remove(dato);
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
