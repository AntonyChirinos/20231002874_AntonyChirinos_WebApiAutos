using CrudBaseDatos.Models;

namespace CrudBaseDatos
{
    public interface IAutoRepository
    {
        Task<List<Auto>> ObtenerTodos();
        Task<Auto?> ObtenerPorId(int id);
        Task Agregar(Auto auto);
        void Actualizar(Auto auto);
        void Eliminar(Auto auto);
        Task<bool> Guardar();
    }
}
