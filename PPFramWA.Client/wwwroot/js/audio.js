window.audioGame = {
    musica: null,
    volumenGeneral: 100,
    volumenEfectos: 100,
    volumenMusica: 70,
    silenciado: false,

    iniciarMusica: function (ruta) {
        try {
            if (!this.musica) {
                this.musica = new Audio(ruta);
                this.musica.loop = true;
                this.musica.preload = 'auto';
            }
            this.actualizarVolumenMusica();
            const playPromise = this.musica.play();
            if (playPromise && typeof playPromise.catch === 'function') {
                playPromise.catch(error => console.log('No se pudo iniciar la música:', error));
            }
        } catch (error) {
            console.log('No se pudo iniciar la música:', error);
        }
    },

    reproducirEfecto: function (ruta) {
        try {
            if (this.silenciado) return;
            const volumen = this._volumenEfectivo(this.volumenEfectos);
            if (volumen <= 0) return;

            const efecto = new Audio(ruta);
            efecto.volume = volumen;
            const playPromise = efecto.play();
            if (playPromise && typeof playPromise.catch === 'function') {
                playPromise.catch(error => console.log('No se pudo reproducir el efecto:', error));
            }
        } catch (error) {
            console.log('No se pudo reproducir el efecto:', error);
        }
    },

    configurarVolumen: function (general, efectos, musica, silenciado) {
        this.volumenGeneral = this._clamp(general);
        this.volumenEfectos = this._clamp(efectos);
        this.volumenMusica = this._clamp(musica);
        this.silenciado = !!silenciado;
        this.actualizarVolumenMusica();
    },

    obtenerEstado: function () {
        return {
            volumenGeneral: this.volumenGeneral,
            volumenEfectos: this.volumenEfectos,
            volumenMusica: this.volumenMusica,
            silenciado: this.silenciado
        };
    },

    actualizarVolumenMusica: function () {
        if (!this.musica) return;
        this.musica.volume = this.silenciado ? 0 : this._volumenEfectivo(this.volumenMusica);
    },

    _volumenEfectivo: function (volumenEspecifico) {
        const general = this._clamp(this.volumenGeneral) / 100;
        const especifico = this._clamp(volumenEspecifico) / 100;
        return Math.max(0, Math.min(1, general * especifico));
    },

    _clamp: function (valor) {
        const n = Number(valor);
        if (Number.isNaN(n)) return 0;
        return Math.max(0, Math.min(100, n));
    }
};

document.addEventListener('click', function (event) {
    const objetivo = event.target.closest('button, [role="button"]');
    if (!objetivo) return;
    if (objetivo.classList.contains('cultivo')) return;
    if (objetivo.disabled) return;

    window.audioGame.reproducirEfecto('/audio/boton.mp3');
});
