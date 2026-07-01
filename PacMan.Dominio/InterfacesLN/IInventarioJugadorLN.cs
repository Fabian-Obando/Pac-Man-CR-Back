using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IInventarioJugadorLN
    {
        Respuesta<List<TInventarioJugador>> Listar();
        Respuesta<TInventarioJugador> Obtener(int id);
        Respuesta<bool> Agregar(TInventarioJugador entidad);
        Respuesta<bool> Modificar(TInventarioJugador entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
