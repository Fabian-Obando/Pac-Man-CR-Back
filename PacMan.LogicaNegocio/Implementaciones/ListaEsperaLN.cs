using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class ListaEsperaLN : IListaEsperaLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public ListaEsperaLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TListaEspera>> Listar()
        {
            try
            {
                var datos = _context.Set<ListaEspera>().AsNoTracking().ToList();
                return new Respuesta<List<TListaEspera>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TListaEspera>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TListaEspera>> { Estado = false, Mensaje = ex.Message, Datos = new List<TListaEspera>() };
            }
        }

        public Respuesta<TListaEspera> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<ListaEspera>().Find(id);
                if (dato == null) return new Respuesta<TListaEspera> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TListaEspera> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TListaEspera>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TListaEspera> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TListaEspera entidad)
        {
            try
            {
                var dato = _mapper.Map<ListaEspera>(entidad);
                _context.Set<ListaEspera>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TListaEspera entidad)
        {
            try
            {
                var dato = _context.Set<ListaEspera>().Find(entidad.EsperaId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<ListaEspera>(entidad);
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
                var dato = _context.Set<ListaEspera>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<ListaEspera>().Remove(dato);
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
