using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IHistorialFrutaLN
    {
        Respuesta<List<THistorialFruta>> Listar();
        Respuesta<THistorialFruta> Obtener(int id);
        Respuesta<bool> Agregar(THistorialFruta entidad);
        Respuesta<bool> Modificar(THistorialFruta entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
