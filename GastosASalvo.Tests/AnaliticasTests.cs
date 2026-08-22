using GastosASalvo.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace GastosASalvo.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class AnaliticasTests
    {
        [TestInitialize]
        public void PrepararPrueba()
        {
            BaseDatosMemoria.LimpiarDatos();
        }

        [TestCleanup]
        public void LimpiarPrueba()
        {
            BaseDatosMemoria.LimpiarDatos();
        }

        private static Gasto CrearGasto(
            int id,
            DateTime fecha,
            double cantidad)
        {
            return new Gasto(
                id,
                fecha,
                cantidad,
                $"Gasto {id}",
                new[] { Categoria.Otros });
        }

        [TestMethod]
        public void Top10_DevuelveComoMaximoDiezOrdenados()
        {
            for (int id = 1; id <= 12; id++)
            {
                BaseDatosMemoria.AgregarGasto(
                    CrearGasto(
                        id,
                        new DateTime(2026, 8, id),
                        id * 10));
            }

            Gasto[] resultado =
                Analiticas.ObtenerTop10Gastos().ToArray();

            Assert.HasCount(10, resultado);

            double[] cantidades = resultado
                .Select(gasto => gasto.Cantidad)
                .ToArray();

            CollectionAssert.AreEqual(
                new double[]
                {
                    120, 110, 100, 90, 80,
                    70, 60, 50, 40, 30
                },
                cantidades);
        }

        [TestMethod]
        public void GastoMayor_DevuelveMayorDentroDelRango()
        {
            BaseDatosMemoria.AgregarGasto(
                CrearGasto(1, new DateTime(2026, 8, 2), 100));

            BaseDatosMemoria.AgregarGasto(
                CrearGasto(2, new DateTime(2026, 8, 4), 300));

            BaseDatosMemoria.AgregarGasto(
                CrearGasto(3, new DateTime(2026, 8, 10), 900));

            Gasto? resultado =
                Analiticas.ObtenerGastoMasGrande(
                    new DateTime(2026, 8, 1),
                    new DateTime(2026, 8, 5));

            Assert.IsNotNull(resultado);
            Assert.AreEqual(2, resultado.Id);
        }

        [TestMethod]
        public void GastoMayor_SinResultados_DevuelveNull()
        {
            BaseDatosMemoria.AgregarGasto(
                CrearGasto(1, new DateTime(2026, 8, 10), 100));

            Gasto? resultado =
                Analiticas.ObtenerGastoMasGrande(
                    new DateTime(2026, 8, 1),
                    new DateTime(2026, 8, 5));

            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void GastoMayor_IncluyeTodaLaFechaFinal()
        {
            BaseDatosMemoria.AgregarGasto(
                CrearGasto(
                    1,
                    new DateTime(2026, 8, 5, 20, 0, 0),
                    500));

            Gasto? resultado =
                Analiticas.ObtenerGastoMasGrande(
                    new DateTime(2026, 8, 1),
                    new DateTime(2026, 8, 5));

            Assert.IsNotNull(resultado);
            Assert.AreEqual(1, resultado.Id);
        }

        [TestMethod]
        public void BaseDatos_EliminarGasto_EliminaPorId()
        {
            BaseDatosMemoria.AgregarGasto(
                CrearGasto(1, new DateTime(2026, 8, 1), 100));

            BaseDatosMemoria.AgregarGasto(
                CrearGasto(2, new DateTime(2026, 8, 2), 200));

            BaseDatosMemoria.EliminarGasto(1);

            Gasto[] resultado =
                BaseDatosMemoria.Gastos.ToArray();

            Assert.HasCount(1, resultado);
            Assert.AreEqual(2, resultado[0].Id);
        }
    }
}
