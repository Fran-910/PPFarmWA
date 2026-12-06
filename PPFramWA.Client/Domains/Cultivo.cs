
using PPFarmWA.Shared.Catalogos;
using PPFramWA.Client.Services;

namespace PPFramWA.Client.Domains
{
    public class Cultivo
    {
        public int vida { get; set; }
        public int vidaMaxima { get; set; }
        public int xp { get; set; }
        public int points { get; set; }
        public string skinRoute { get; set; } = string.Empty;

        public JugadorState jugadorStateCultivo;

        private readonly JugadorServicio _jugadorServicio;
        private bool cosechaEnProceso;

        // Valores base del cultivo.
        public float VIDA_BASE { get; set; } = 10f;
        public float ESCALA { get; set; } = 5f;

        public Cultivo(
            JugadorState jugadorState,
            JugadorServicio jugadorServicio)
        {
            jugadorStateCultivo = jugadorState;
            _jugadorServicio = jugadorServicio;

            ResetCultivo();
        }

        public void ResetCultivo()
        {
            var jugador = jugadorStateCultivo.__jugador;

            if (jugador == null)
                return;

            int nivel = Math.Max(1, jugador.level);

            int vidaCalculada = (int)MathF.Round(
                VIDA_BASE +
                MathF.Pow(nivel - 1, 2) * ESCALA);

            vida = vidaCalculada;
            vidaMaxima = vidaCalculada;
            xp = 0;
            points = 0;
        }

        public void CalcularSkin()
        {
            var jugador = jugadorStateCultivo.__jugador;

            if (jugador == null || CultivosSkin.values.Count == 0)
                return;

            var umbralSeguro = CultivosSkin.values
                .Where(x => x.Key >= jugador.level)
                .Select(x => (int?)x.Key)
                .Min();

            int umbralDeNivelActual =
                umbralSeguro ?? CultivosSkin.values.Keys.Max();

            skinRoute =
                $"/Cultivo{CultivosSkin.values[umbralDeNivelActual]}.png";
        }

        // Lógica de golpe y daño del cultivo.
        public async Task Golpeado(int damage)
        {
            var jugador = jugadorStateCultivo.__jugador;

            if (jugador == null || damage <= 0 || vida <= 0)
                return;

            var currentTool = jugador.currentItem;

            if (currentTool == null)
                return;

            if (currentTool.durabilidad <= 0 &&
                currentTool.durabilidad != -1)
            {
                return;
            }

            if (currentTool.durabilidad != -1)
            {
                currentTool.durabilidad--;

                if (currentTool.durabilidad <= 0)
                {
                    currentTool.durabilidad = 0;

                    jugador.CambioUltimaHerramienta(0);
                    jugador.ItemDestroy(currentTool);
                }
            }

            vida -= damage;

            if (vida <= 0)
            {
                vida = 0;
                await Cosechado();
            }
        }

        // La XP se mantiene en el cliente.
        // Los Points se calculan y acreditan desde el servidor.
        public async Task Cosechado()
        {
            if (cosechaEnProceso)
                return;

            cosechaEnProceso = true;

            try
            {
                var jugador = jugadorStateCultivo.__jugador;

                if (jugador == null)
                    return;

                // Mantener la fórmula original de experiencia.
                int xpGain = jugador.level * 5;

                xp = xpGain;
                points = 0;

                jugador.experiencia += xpGain;

                // Solicitar los Points al servidor.
                var resultado =
                    await _jugadorServicio.AcreditarPointsPorCosecha(
                        jugador.Id);

                if (resultado.Exito)
                {
                    // Mostrar la recompensa recibida.
                    points = resultado.Recompensa;

                    // Actualizar el saldo confirmado por el servidor.
                    jugador.points = resultado.Points;
                }
                else
                {
                    Console.WriteLine(
                        $"No se acreditaron Points: {resultado.Mensaje}");
                }

                // Mantener el sistema original de subida de nivel.
                jugador.SubirDeNivel();

                // Guardar el nivel y la experiencia.
                var guardado =
                    await _jugadorServicio.GuardarPartida(jugador);

                if (!guardado.Exito)
                {
                    Console.WriteLine(
                        $"Error al guardar la partida: {guardado.Mensaje}");
                }

                jugadorStateCultivo.NotificarCambios();
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Error durante la cosecha: {ex.Message}");
            }
            finally
            {
                cosechaEnProceso = false;
            }
        }

        // Segundos que tarda el cultivo en volver a estar listo.
        // Se calcula con el nivel actual del jugador.
        public double CooldownSegundos
        {
            get
            {
                var jugador = jugadorStateCultivo.__jugador;
                if (jugador == null)
                    return 10.0;

                int nivel = Math.Max(1, jugador.level);
                return 10.0 / (1.0 + (nivel - 1) * 0.1);
            }
        }

        // Tiempo que tarda el cultivo en volver a crecer.
        // Este cooldown es del cultivo, no de la recompensa del servidor.
        public async Task CooldownCultivo()
        {
            if (jugadorStateCultivo.__jugador == null)
                return;

            await Task.Delay(TimeSpan.FromSeconds(CooldownSegundos));

            ResetCultivo();
        }

        public async Task HitCooldown()
        {
            await Task.Delay(350);
        }
    }
}
