using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface ISalaLN
    {
        Respuesta<List<TSala>> Listar();
        Respuesta<TSala> Obtener(int id);
        Respuesta<bool> Agregar(TSala entidad);
        Respuesta<bool> Modificar(TSala entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
