using System;
using System.Collections.Generic;
using System.Linq;

namespace GastosASalvo.Business
{
    public static class Analiticas
    {
        public static IEnumerable<Gasto> ObtenerTop10Gastos()
        {
            return BaseDatosMemoria.Gastos
                .OrderByDescending(g => g.Cantidad)
                .Take(10);
        }

        public static Gasto? ObtenerGastoMasGrande(DateTime fechaInicio, DateTime fechaFin)
        {
            return BaseDatosMemoria.Gastos
                .Where(g => g.Fecha >= fechaInicio && g.Fecha <= fechaFin)
                .OrderByDescending(g => g.Cantidad)
                .FirstOrDefault();
        }
    }
}
