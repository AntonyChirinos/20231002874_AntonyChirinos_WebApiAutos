using CrudBaseDatos.Models;

namespace CrudBaseDatos.Services
{
    public class AutoDomainService
    {
        public void ValidarAuto(Auto auto)
        {
            if (auto.Precio <= 0) throw new Exception("El precio debe ser mayor a cero.");
            if (string.IsNullOrEmpty(auto.Nombre)) throw new Exception("El nombre es obligatorio.");
        }
    }
}
