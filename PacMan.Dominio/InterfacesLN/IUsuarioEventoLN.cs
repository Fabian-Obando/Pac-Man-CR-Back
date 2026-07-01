using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IUsuarioEventoLN
    {
        Respuesta<List<TUsuarioEvento>> Listar();
        Respuesta<TUsuarioEvento> Obtener(int id);
        Respuesta<bool> Agregar(TUsuarioEvento entidad);
        Respuesta<bool> Modificar(TUsuarioEvento entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
