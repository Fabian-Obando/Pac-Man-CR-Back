using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IMapaLN
    {
        Respuesta<List<TMapa>> Listar();
        Respuesta<TMapa> Obtener(int id);
        Respuesta<bool> Agregar(TMapa entidad);
        Respuesta<bool> Modificar(TMapa entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
