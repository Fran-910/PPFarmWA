namespace PPFarmWA.BD.Datos.Entity
{
    public class Configuracion : EntityBase
    {
        public int JugadorId { get; set; }
        public int VolumenGeneral { get; set; } = 100;
        public int VolumenEfectos { get; set; } = 100;
        public int VolumenMusica { get; set; } = 70;
        public bool Silenciado { get; set; } = false;
    }
}
