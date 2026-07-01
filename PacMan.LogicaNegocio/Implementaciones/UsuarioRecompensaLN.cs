using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class UsuarioRecompensaLN : IUsuarioRecompensaLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public UsuarioRecompensaLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TUsuarioRecompensa>> Listar()
        {
            try
            {
                var datos = _context.Set<UsuarioRecompensa>().AsNoTracking().ToList();
                return new Respuesta<List<TUsuarioRecompensa>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TUsuarioRecompensa>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TUsuarioRecompensa>> { Estado = false, Mensaje = ex.Message, Datos = new List<TUsuarioRecompensa>() };
            }
        }

        public Respuesta<TUsuarioRecompensa> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<UsuarioRecompensa>().Find(id);
                if (dato == null) return new Respuesta<TUsuarioRecompensa> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TUsuarioRecompensa> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TUsuarioRecompensa>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TUsuarioRecompensa> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TUsuarioRecompensa entidad)
        {
            try
            {
                var dato = _mapper.Map<UsuarioRecompensa>(entidad);
                _context.Set<UsuarioRecompensa>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TUsuarioRecompensa entidad)
        {
            try
            {
                var dato = _context.Set<UsuarioRecompensa>().Find(entidad.UsuarioRecompensaId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<UsuarioRecompensa>(entidad);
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
                var dato = _context.Set<UsuarioRecompensa>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<UsuarioRecompensa>().Remove(dato);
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
