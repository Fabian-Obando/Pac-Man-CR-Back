using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IConfiguracionUsuarioLN
    {
        Respuesta<List<TConfiguracionUsuario>> Listar();
        Respuesta<TConfiguracionUsuario> Obtener(int id);
        Respuesta<bool> Agregar(TConfiguracionUsuario entidad);
        Respuesta<bool> Modificar(TConfiguracionUsuario entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
