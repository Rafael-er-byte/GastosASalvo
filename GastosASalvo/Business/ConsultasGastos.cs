using System.Collections.Generic;
using System.Linq;

namespace GastosASalvo.Business
{
    public static class ConsultasGastos
    {
        public static IEnumerable<Gasto> ObtenerTop10Gastos()
        {
            return BaseDatosMemoria.Gastos
                .OrderByDescending(g => g.Cantidad)
                .Take(10);
        }
    }
}
