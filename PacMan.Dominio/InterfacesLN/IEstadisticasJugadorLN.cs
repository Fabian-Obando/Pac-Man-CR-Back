using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IEstadisticasJugadorLN
    {
        Respuesta<List<TEstadisticasJugador>> Listar();
        Respuesta<TEstadisticasJugador> Obtener(int id);
        Respuesta<bool> Agregar(TEstadisticasJugador entidad);
        Respuesta<bool> Modificar(TEstadisticasJugador entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
