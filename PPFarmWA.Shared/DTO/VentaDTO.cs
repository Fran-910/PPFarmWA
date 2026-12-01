using System;
using System.Collections.Generic;
using System.Text;

namespace PPFarmWA.Shared.DTO
{
    public class VentaDTO
    {
        public int Id { get; set; }

        public int idJugadorVendedor { get; set; }

        public int? idJugadorComprador { get; set; }

        public int cantidadVenta { get; set; }

        public double precioVenta { get; set; }

        public int idRecurso { get; set; }

        public string? nombreRecurso { get; set; }
        public string? nombreJugadorVendedor { get; set; }
        public int eficiencia { get; set; }
        public int durabilidadItem { get; set; }
        public int durabilidadMaxima { get; set; }

    }
}
