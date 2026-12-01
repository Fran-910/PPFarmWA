using PPFarmWA.BD.Datos;
using PPFarmWA.BD.Datos.Entity;

namespace PPFarmWA.Server
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            var recursosIniciales = new List<Recurso>()
            {
                new Recurso()
                {
                    nombre = "Pala",
                    descripcion = "Tu primera herramienta para gestionar tus cultivos.",
                    eficiencia = 1,
                    durabilidad = -1,
                    valor = 0,
                    deTienda = false,
                    idRareza = Shared.Enum.RarezaEnum.Comun
                },
                new Recurso()
                    {
                        nombre = "Pico",
                        descripcion = "",
                        eficiencia = 5,
                        durabilidad = 100,
                        valor = 5,
                        deTienda = true,
                        idRareza = Shared.Enum.RarezaEnum.Comun
                    },
                    new Recurso()
                    {
                        nombre = "Pala de Oro",
                        descripcion = "",
                        eficiencia = 10,
                        durabilidad = 150,
                        valor = 10,
                        deTienda = true,
                        idRareza = Shared.Enum.RarezaEnum.Comun
                    },
                    new Recurso()
                    {
                        nombre = "Pico de Oro",
                        descripcion = "Pico forjado en oro para una cosecha veloz.",
                        eficiencia = 35,
                        durabilidad = 300,
                        valor = 30,
                        deTienda = true,
                        tipo = Shared.Enum.TipoItemEnum.Herramienta,
                        idRareza = Shared.Enum.RarezaEnum.Raro
                    },
                    new Recurso()
                    {
                        nombre = "Azada de Oro",
                        descripcion = "Azada dorada de gran equilibrio para cultivos intermedios.",
                        eficiencia = 60,
                        durabilidad = 450,
                        valor = 55,
                        deTienda = true,
                        tipo = Shared.Enum.TipoItemEnum.Herramienta,
                        idRareza = Shared.Enum.RarezaEnum.Raro
                    },
                    new Recurso()
                    {
                        nombre = "Pala de Diamante",
                        descripcion = "Pala reforzada con hoja de diamante de alta durabilidad.",
                        eficiencia = 100,
                        durabilidad = 600,
                        valor = 100,
                        deTienda = true,
                        tipo = Shared.Enum.TipoItemEnum.Herramienta,
                        idRareza = Shared.Enum.RarezaEnum.Raro
                    },
                    new Recurso()
                    {
                        nombre = "Pico de Diamante",
                        descripcion = "Pico de diamante tallado para romper cultivos resistentes.",
                        eficiencia = 170,
                        durabilidad = 950,
                        valor = 210,
                        deTienda = true,
                        tipo = Shared.Enum.TipoItemEnum.Herramienta,
                        idRareza = Shared.Enum.RarezaEnum.Epico
                    },
                    new Recurso()
                    {
                        nombre = "Guadaña de Hierro",
                        descripcion = "Guadaña de hierro templado con gran poder de corte.",
                        eficiencia = 280,
                        durabilidad = 1400,
                        valor = 420,
                        deTienda = true,
                        tipo = Shared.Enum.TipoItemEnum.Herramienta,
                        idRareza = Shared.Enum.RarezaEnum.Epico
                    },
                    new Recurso()
                    {
                        nombre = "Guadaña de Diamante",
                        descripcion = "Guadaña de hoja cristalina diseñada para cosechas avanzadas.",
                        eficiencia = 480,
                        durabilidad = 1950,
                        valor = 780,
                        deTienda = true,
                        tipo = Shared.Enum.TipoItemEnum.Herramienta,
                        idRareza = Shared.Enum.RarezaEnum.Epico
                    },
                    new Recurso()
                    {
                        nombre = "Guadaña de Fuego",
                        descripcion = "Guadaña legendaria envuelta en llamas de máxima eficiencia.",
                        eficiencia = 800,
                        durabilidad = 2600,
                        valor = 1400,
                        deTienda = true,
                        tipo = Shared.Enum.TipoItemEnum.Herramienta,
                        idRareza = Shared.Enum.RarezaEnum.Legendario
                    }
            };

            foreach (var recurso in recursosIniciales)
            {
                var existente = db.Recursos.FirstOrDefault(r => r.nombre == recurso.nombre);
                if (existente is null)
                {
                    db.Recursos.Add(recurso);
                }
                else
                {
                    existente.descripcion = recurso.descripcion;
                    existente.eficiencia = recurso.eficiencia;
                    existente.durabilidad = recurso.durabilidad;
                    existente.valor = recurso.valor;
                    existente.deTienda = recurso.deTienda;
                    existente.tipo = recurso.tipo;
                    existente.idRareza = recurso.idRareza;
                }
            }

            db.SaveChanges();
        }
    }
}