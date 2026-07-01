using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IUsuarioSkinLN
    {
        Respuesta<List<TUsuarioSkin>> Listar();
        Respuesta<TUsuarioSkin> Obtener(int id);
        Respuesta<bool> Agregar(TUsuarioSkin entidad);
        Respuesta<bool> Modificar(TUsuarioSkin entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
