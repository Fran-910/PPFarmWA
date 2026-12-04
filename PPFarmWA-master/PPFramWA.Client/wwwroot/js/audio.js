
window.audioGame = {
    musica: null,
    volumenGeneral: 1,
    volumenEfectos: 1,
    volumenMusica: 0.7,

    // Iniciar música de fondo
    iniciarMusica: function (ruta) {
        if (!this.musica) {
            this.musica = new Audio(ruta);
            this.musica.loop = true;
        }

        this.actualizarVolumen();

        this.musica.play().catch(error => {
            console.log("No se pudo iniciar la música:", error);
        });
    },

    // Reproducir sonidos de efectos
    reproducirEfecto: function (ruta) {
        const efecto = new Audio(ruta);

        efecto.volume = this.volumenGeneral * this.volumenEfectos;

        efecto.play().catch(error => {
            console.log("No se pudo reproducir el efecto:", error);
        });
    },

    // Configurar volúmenes independientes
    configurarVolumen: function (general, efectos, musica) {
        this.volumenGeneral = Math.max(0, Math.min(100, general)) / 100;
        this.volumenEfectos = Math.max(0, Math.min(100, efectos)) / 100;
        this.volumenMusica = Math.max(0, Math.min(100, musica)) / 100;

        this.actualizarVolumen();
    },

    // Actualizar volumen de música
    actualizarVolumen: function () {
        if (this.musica) {
            this.musica.volume = this.volumenGeneral * this.volumenMusica;
        }
    },

    // Detener música de fondo
    detenerMusica: function () {
        if (this.musica) {
            this.musica.pause();
            this.musica.currentTime = 0;
        }
    }
};

// Sonido automático para los botones
document.addEventListener("click", function (event) {
    const boton = event.target.closest(
        'button, [role="button"], input[type="button"], input[type="submit"]'
    );

    if (!boton || boton.disabled) return;

    // Los cultivos no utilizan el sonido de botón.
    // Ellos reproducen exclusivamente cosecha.mp3 desde CultivoComponent.
    if (boton.classList.contains("cultivo")) return;

    if (window.audioGame) {
        window.audioGame.reproducirEfecto("/audio/boton.mp3");
    }
});
