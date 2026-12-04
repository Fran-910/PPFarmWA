
using Microsoft.JSInterop;

namespace PPFarmWA.Client.Services
{
    public class AudioServicio
    {
        private readonly IJSRuntime _js;

        public AudioServicio(IJSRuntime js)
        {
            _js = js;
        }

        // Iniciar música de fondo
        public async Task IniciarMusica()
        {
            await _js.InvokeVoidAsync(
                "audioGame.iniciarMusica",
                "/audio/musica-fondo.mp3"
            );
        }

        // Reproducir sonido de los botones
        public async Task ReproducirBoton()
        {
            await _js.InvokeVoidAsync(
                "audioGame.reproducirEfecto",
                "/audio/boton.mp3"
            );
        }

        // Reproducir sonido de cosecha
        public async Task ReproducirCosecha()
        {
            await _js.InvokeVoidAsync(
                "audioGame.reproducirEfecto",
                "/audio/cosecha.mp3"
            );
        }

        // Configurar volúmenes independientes
        public async Task ConfigurarVolumen(
            int general,
            int efectos,
            int musica)
        {
            await _js.InvokeVoidAsync(
                "audioGame.configurarVolumen",
                general,
                efectos,
                musica
            );
        }

        // Detener música de fondo
        public async Task DetenerMusica()
        {
            await _js.InvokeVoidAsync(
                "audioGame.detenerMusica"
            );
        }
    }
}
