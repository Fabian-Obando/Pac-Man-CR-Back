using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IListaEsperaLN
    {
        Respuesta<List<TListaEspera>> Listar();
        Respuesta<TListaEspera> Obtener(int id);
        Respuesta<bool> Agregar(TListaEspera entidad);
        Respuesta<bool> Modificar(TListaEspera entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
