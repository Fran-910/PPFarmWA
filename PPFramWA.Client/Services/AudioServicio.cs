using Microsoft.JSInterop;

namespace PPFramWA.Client.Services
{
    public class AudioServicio
    {
        private readonly IJSRuntime _js;

        public AudioServicio(IJSRuntime js)
        {
            _js = js;
        }

        public async Task IniciarMusicaAsync()
        {
            await _js.InvokeVoidAsync("audioGame.iniciarMusica", "/audio/musica-fondo.mp3");
        }

        public async Task ReproducirBotonAsync()
        {
            await _js.InvokeVoidAsync("audioGame.reproducirEfecto", "/audio/boton.mp3");
        }

        public async Task ReproducirCosechaAsync()
        {
            await _js.InvokeVoidAsync("audioGame.reproducirEfecto", "/audio/cosecha.mp3");
        }

        public async Task ConfigurarVolumenAsync(int general, int efectos, int musica, bool silenciado)
        {
            await _js.InvokeVoidAsync("audioGame.configurarVolumen", general, efectos, musica, silenciado);
        }
    }
}
