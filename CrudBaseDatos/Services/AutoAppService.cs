using CrudBaseDatos.Models;

namespace CrudBaseDatos.Services
{
    public class AutoAppService
    {
        private readonly IAutoRepository _repo;
        private readonly AutoDomainService _domain;

        public AutoAppService(IAutoRepository repo, AutoDomainService domain)
        {
            _repo = repo;
            _domain = domain;
        }

        public async Task<Auto> Crear(Auto auto)
        {
            _domain.ValidarAuto(auto);
            await _repo.Agregar(auto);
            await _repo.Guardar();
            return auto;
        }

        public async Task<List<Auto>> Listar() => await _repo.ObtenerTodos();

        public async Task<Auto?> Obtener(int id) => await _repo.ObtenerPorId(id);

        public async Task Actualizar(Auto auto)
        {
            _domain.ValidarAuto(auto);
            _repo.Actualizar(auto);
            await _repo.Guardar();
        }

        public async Task<bool> Eliminar(int id)
        {
            var auto = await _repo.ObtenerPorId(id);
            if (auto == null) return false;
            _repo.Eliminar(auto);
            return await _repo.Guardar();
        }
    }
}
