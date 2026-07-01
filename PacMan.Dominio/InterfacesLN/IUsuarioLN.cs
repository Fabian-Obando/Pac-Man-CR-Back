using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IUsuarioLN
    {
        Respuesta<List<TUsuario>> Listar();
        Respuesta<TUsuario> Obtener(int id);
        Respuesta<bool> Agregar(TUsuario entidad);
        Respuesta<bool> Modificar(TUsuario entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
