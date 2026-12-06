using PPFarmWA.BD.Datos.Entity;

namespace PPFarmWA.Repositorio.Repositorios
{
    public interface IConfiguracionRepositorio : IRepositorio<Configuracion>
    {
        Task<Configuracion?> GetByJugadorIdAsync(int jugadorId);
        Task<Configuracion> UpsertByJugadorIdAsync(Configuracion configuracion);
    }
}
