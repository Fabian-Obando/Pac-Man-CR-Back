using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class RankingGlobalLN : IRankingGlobalLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public RankingGlobalLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TRankingGlobal>> Listar()
        {
            try
            {
                var datos = _context.Set<RankingGlobal>().AsNoTracking().ToList();
                return new Respuesta<List<TRankingGlobal>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TRankingGlobal>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TRankingGlobal>> { Estado = false, Mensaje = ex.Message, Datos = new List<TRankingGlobal>() };
            }
        }

        public Respuesta<TRankingGlobal> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<RankingGlobal>().Find(id);
                if (dato == null) return new Respuesta<TRankingGlobal> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TRankingGlobal> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TRankingGlobal>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TRankingGlobal> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TRankingGlobal entidad)
        {
            try
            {
                var dato = _mapper.Map<RankingGlobal>(entidad);
                _context.Set<RankingGlobal>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TRankingGlobal entidad)
        {
            try
            {
                var dato = _context.Set<RankingGlobal>().Find(entidad.RankingId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<RankingGlobal>(entidad);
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
                var dato = _context.Set<RankingGlobal>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<RankingGlobal>().Remove(dato);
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
