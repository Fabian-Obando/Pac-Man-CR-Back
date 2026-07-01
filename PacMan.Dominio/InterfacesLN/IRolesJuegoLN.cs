using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IRolesJuegoLN
    {
        Respuesta<List<TRolesJuego>> Listar();
        Respuesta<TRolesJuego> Obtener(int id);
        Respuesta<bool> Agregar(TRolesJuego entidad);
        Respuesta<bool> Modificar(TRolesJuego entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
