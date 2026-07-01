using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IUsuarioLogroLN
    {
        Respuesta<List<TUsuarioLogro>> Listar();
        Respuesta<TUsuarioLogro> Obtener(int id);
        Respuesta<bool> Agregar(TUsuarioLogro entidad);
        Respuesta<bool> Modificar(TUsuarioLogro entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
