using System;
using System.Collections.Generic;

namespace GastosASalvo.Business
{
    public static class BaseDatosMemoria
    {
        private static List<Gasto> _gastos = new List<Gasto>();

        public static IEnumerable<Gasto> Gastos => _gastos;

        public static void AgregarGasto(Gasto gasto)
        {
            _gastos.Add(gasto);
        }

        public static void EliminarGasto(int id)
        {
            _gastos.RemoveAll(g => g.Id == id);
        }

        public static void LimpiarDatos()
        {
            _gastos.Clear();
        }
    }
}
