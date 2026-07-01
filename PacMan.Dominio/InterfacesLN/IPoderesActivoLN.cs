using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IPoderesActivoLN
    {
        Respuesta<List<TPoderesActivo>> Listar();
        Respuesta<TPoderesActivo> Obtener(int id);
        Respuesta<bool> Agregar(TPoderesActivo entidad);
        Respuesta<bool> Modificar(TPoderesActivo entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
