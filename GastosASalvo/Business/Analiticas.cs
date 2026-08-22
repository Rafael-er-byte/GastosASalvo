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
                .Where(g => g.Fecha.Date >= fechaInicio.Date && g.Fecha.Date <= fechaFin.Date)
                .OrderByDescending(g => g.Cantidad)
                .FirstOrDefault();
        }

        public static double Promedio(Categoria? categoria)
        {
            var gastos = BaseDatosMemoria.Gastos.AsEnumerable();

            if (categoria.HasValue)
            {
                gastos = gastos.Where(g => g.Categorias.Contains(categoria.Value));
            }

            return gastos.Any() ? gastos.Average(g => g.Cantidad) : 0;
        }
    }
}
