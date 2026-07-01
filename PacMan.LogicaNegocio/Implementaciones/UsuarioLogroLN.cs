using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class UsuarioLogroLN : IUsuarioLogroLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public UsuarioLogroLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TUsuarioLogro>> Listar()
        {
            try
            {
                var datos = _context.Set<UsuarioLogro>().AsNoTracking().ToList();
                return new Respuesta<List<TUsuarioLogro>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TUsuarioLogro>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TUsuarioLogro>> { Estado = false, Mensaje = ex.Message, Datos = new List<TUsuarioLogro>() };
            }
        }

        public Respuesta<TUsuarioLogro> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<UsuarioLogro>().Find(id);
                if (dato == null) return new Respuesta<TUsuarioLogro> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TUsuarioLogro> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TUsuarioLogro>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TUsuarioLogro> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TUsuarioLogro entidad)
        {
            try
            {
                var dato = _mapper.Map<UsuarioLogro>(entidad);
                _context.Set<UsuarioLogro>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TUsuarioLogro entidad)
        {
            try
            {
                var dato = _context.Set<UsuarioLogro>().Find(entidad.UsuarioLogroId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<UsuarioLogro>(entidad);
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
                var dato = _context.Set<UsuarioLogro>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<UsuarioLogro>().Remove(dato);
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
