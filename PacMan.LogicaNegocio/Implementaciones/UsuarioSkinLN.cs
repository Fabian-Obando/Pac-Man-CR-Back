using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class UsuarioSkinLN : IUsuarioSkinLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public UsuarioSkinLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TUsuarioSkin>> Listar()
        {
            try
            {
                var datos = _context.Set<UsuarioSkin>().AsNoTracking().ToList();
                return new Respuesta<List<TUsuarioSkin>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TUsuarioSkin>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TUsuarioSkin>> { Estado = false, Mensaje = ex.Message, Datos = new List<TUsuarioSkin>() };
            }
        }

        public Respuesta<TUsuarioSkin> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<UsuarioSkin>().Find(id);
                if (dato == null) return new Respuesta<TUsuarioSkin> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TUsuarioSkin> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TUsuarioSkin>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TUsuarioSkin> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TUsuarioSkin entidad)
        {
            try
            {
                var dato = _mapper.Map<UsuarioSkin>(entidad);
                _context.Set<UsuarioSkin>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TUsuarioSkin entidad)
        {
            try
            {
                var dato = _context.Set<UsuarioSkin>().Find(entidad.UsuarioSkinId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<UsuarioSkin>(entidad);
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
                var dato = _context.Set<UsuarioSkin>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<UsuarioSkin>().Remove(dato);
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
