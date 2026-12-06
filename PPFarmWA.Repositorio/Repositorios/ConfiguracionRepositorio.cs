using Microsoft.EntityFrameworkCore;
using PPFarmWA.BD.Datos;
using PPFarmWA.BD.Datos.Entity;

namespace PPFarmWA.Repositorio.Repositorios
{
    public class ConfiguracionRepositorio : Repositorio<Configuracion>, IConfiguracionRepositorio
    {
        public ConfiguracionRepositorio(AppDbContext context) : base(context)
        {
        }

        public async Task<Configuracion?> GetByJugadorIdAsync(int jugadorId)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.JugadorId == jugadorId);
        }

        public async Task<Configuracion> UpsertByJugadorIdAsync(Configuracion configuracion)
        {
            var existente = await _dbSet.FirstOrDefaultAsync(c => c.JugadorId == configuracion.JugadorId);

            if (existente is null)
            {
                await _dbSet.AddAsync(configuracion);
                await _context.SaveChangesAsync();
                return configuracion;
            }

            existente.VolumenGeneral = configuracion.VolumenGeneral;
            existente.VolumenEfectos = configuracion.VolumenEfectos;
            existente.VolumenMusica = configuracion.VolumenMusica;
            existente.Silenciado = configuracion.Silenciado;

            await _context.SaveChangesAsync();
            return existente;
        }
    }
}
