using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IEventosJuegoLN
    {
        Respuesta<List<TEventosJuego>> Listar();
        Respuesta<TEventosJuego> Obtener(int id);
        Respuesta<bool> Agregar(TEventosJuego entidad);
        Respuesta<bool> Modificar(TEventosJuego entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
