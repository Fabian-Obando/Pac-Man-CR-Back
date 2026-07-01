using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IParticipantesPartidumLN
    {
        Respuesta<List<TParticipantesPartidum>> Listar();
        Respuesta<TParticipantesPartidum> Obtener(int id);
        Respuesta<bool> Agregar(TParticipantesPartidum entidad);
        Respuesta<bool> Modificar(TParticipantesPartidum entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
