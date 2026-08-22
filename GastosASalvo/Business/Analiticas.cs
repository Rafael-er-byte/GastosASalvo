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
    }
}
