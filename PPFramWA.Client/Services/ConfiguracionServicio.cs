using PPFarmWA.Shared.DTO;

namespace PPFramWA.Client.Services
{
    public class ConfiguracionServicio
    {
        private readonly ApiServicio _api;

        public ConfiguracionServicio(ApiServicio api)
        {
            _api = api;
        }

        public async Task<ConfiguracionDTO?> ObtenerPorJugadorAsync(int jugadorId)
        {
            return await _api.GetAsync<ConfiguracionDTO>($"api/Configuracion/{jugadorId}");
        }

        public async Task<bool> GuardarAsync(ConfiguracionDTO dto)
        {
            var response = await _api.PutAsync($"api/Configuracion/{dto.JugadorId}", dto);
            return response.IsSuccessStatusCode;
        }
    }
}
