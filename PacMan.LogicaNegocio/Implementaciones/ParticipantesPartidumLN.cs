using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class ParticipantesPartidumLN : IParticipantesPartidumLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public ParticipantesPartidumLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TParticipantesPartidum>> Listar()
        {
            try
            {
                var datos = _context.Set<ParticipantesPartidum>().AsNoTracking().ToList();
                return new Respuesta<List<TParticipantesPartidum>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TParticipantesPartidum>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TParticipantesPartidum>> { Estado = false, Mensaje = ex.Message, Datos = new List<TParticipantesPartidum>() };
            }
        }

        public Respuesta<TParticipantesPartidum> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<ParticipantesPartidum>().Find(id);
                if (dato == null) return new Respuesta<TParticipantesPartidum> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TParticipantesPartidum> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TParticipantesPartidum>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TParticipantesPartidum> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TParticipantesPartidum entidad)
        {
            try
            {
                var dato = _mapper.Map<ParticipantesPartidum>(entidad);
                _context.Set<ParticipantesPartidum>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TParticipantesPartidum entidad)
        {
            try
            {
                var dato = _context.Set<ParticipantesPartidum>().Find(entidad.ParticipanteId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<ParticipantesPartidum>(entidad);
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
                var dato = _context.Set<ParticipantesPartidum>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<ParticipantesPartidum>().Remove(dato);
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
