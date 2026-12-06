using Microsoft.AspNetCore.Mvc;
using PPFarmWA.BD.Datos.Entity;
using PPFarmWA.Repositorio.Repositorios;
using PPFarmWA.Shared.DTO;

namespace PPFarmWA.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfiguracionController : ControllerBase
    {
        private readonly IConfiguracionRepositorio _configuracionRepositorio;
        private readonly IJugadorRepositorio _jugadorRepositorio;

        public ConfiguracionController(
            IConfiguracionRepositorio configuracionRepositorio,
            IJugadorRepositorio jugadorRepositorio)
        {
            _configuracionRepositorio = configuracionRepositorio;
            _jugadorRepositorio = jugadorRepositorio;
        }

        [HttpGet("{jugadorId:int}")]
        public async Task<ActionResult<ConfiguracionDTO>> GetByJugadorId(int jugadorId)
        {
            var jugador = await _jugadorRepositorio.GetByIdAsync(jugadorId);
            if (jugador is null)
                return NotFound($"No existe jugador con id {jugadorId}.");

            var config = await _configuracionRepositorio.GetByJugadorIdAsync(jugadorId);
            if (config is null)
            {
                return Ok(new ConfiguracionDTO
                {
                    JugadorId = jugadorId,
                    VolumenGeneral = 100,
                    VolumenEfectos = 100,
                    VolumenMusica = 70,
                    Silenciado = false
                });
            }

            return Ok(ToDto(config));
        }

        [HttpPut("{jugadorId:int}")]
        public async Task<ActionResult<ConfiguracionDTO>> Upsert(int jugadorId, [FromBody] ConfiguracionDTO dto)
        {
            if (dto is null)
                return BadRequest("Configuración inválida.");

            if (dto.JugadorId != 0 && dto.JugadorId != jugadorId)
                return BadRequest("El jugador de la configuración no coincide con la ruta.");

            var jugador = await _jugadorRepositorio.GetByIdAsync(jugadorId);
            if (jugador is null)
                return NotFound($"No existe jugador con id {jugadorId}.");

            var entidad = new Configuracion
            {
                JugadorId = jugadorId,
                VolumenGeneral = ClampVolumen(dto.VolumenGeneral),
                VolumenEfectos = ClampVolumen(dto.VolumenEfectos),
                VolumenMusica = ClampVolumen(dto.VolumenMusica),
                Silenciado = dto.Silenciado
            };

            var guardada = await _configuracionRepositorio.UpsertByJugadorIdAsync(entidad);
            return Ok(ToDto(guardada));
        }

        private static int ClampVolumen(int valor) => Math.Clamp(valor, 0, 100);

        private static ConfiguracionDTO ToDto(Configuracion c) => new()
        {
            JugadorId = c.JugadorId,
            VolumenGeneral = c.VolumenGeneral,
            VolumenEfectos = c.VolumenEfectos,
            VolumenMusica = c.VolumenMusica,
            Silenciado = c.Silenciado
        };
    }
}
