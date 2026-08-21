using GastosASalvo.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace GastosASalvo.Tests
{
    [TestClass]
    public class ServicioReportesTests
    {
        private static Gasto[] CrearGastos()
        {
            return new[]
            {
                new Gasto(
                    1, new DateTime(2026, 8, 3), 100, "Comida",
                    new[] { Categoria.Alimentacion }),

                new Gasto(
                    2, new DateTime(2026, 8, 1), 200, "Camión",
                    new[] { Categoria.Transporte }),

                new Gasto(
                    3, new DateTime(2026, 8, 5), 300, "Supermercado",
                    new[] { Categoria.Alimentacion, Categoria.Compras }),

                new Gasto(
                    4, new DateTime(2026, 8, 10), 400, "Viaje",
                    new[] { Categoria.Viajes })
            };
        }

        [TestMethod]
        public void TodasLasCategorias_CalculaTotalYPromedio()
        {
            var servicio = new ServicioReportes(CrearGastos());

            Reporte reporte = servicio.generarReporte(
                new DateTime(2026, 8, 1),
                new DateTime(2026, 8, 5),
                new[] { "Todas" });

            Assert.HasCount(3, reporte.Historial);
            Assert.AreEqual(600d, reporte.Total, 0.001d);
            Assert.AreEqual(120d, reporte.PromedioPorDia, 0.001d);
        }

        [TestMethod]
        public void Historial_QuedaOrdenadoPorFecha()
        {
            var servicio = new ServicioReportes(CrearGastos());

            Reporte reporte = servicio.generarReporte(
                new DateTime(2026, 8, 1),
                new DateTime(2026, 8, 5),
                new[] { "Todas" });

            int[] ids = reporte.Historial
                .Select(gasto => gasto.Id)
                .ToArray();

            CollectionAssert.AreEqual(new[] { 2, 1, 3 }, ids);
        }

        [TestMethod]
        public void CategoriaConAcento_FiltraCorrectamente()
        {
            var servicio = new ServicioReportes(CrearGastos());

            Reporte reporte = servicio.generarReporte(
                new DateTime(2026, 8, 1),
                new DateTime(2026, 8, 5),
                new[] { "Alimentación" });

            Assert.HasCount(2, reporte.Historial);
            Assert.AreEqual(400d, reporte.Total, 0.001d);
        }

        [TestMethod]
        public void FechaFinalAnterior_LanzaExcepcion()
        {
            var servicio = new ServicioReportes(CrearGastos());

            Assert.ThrowsExactly<ArgumentException>(() =>
                servicio.generarReporte(
                    new DateTime(2026, 8, 5),
                    new DateTime(2026, 8, 1),
                    new[] { "Todas" }));
        }

        [TestMethod]
        public void Reportes_GeneranIdsConsecutivos()
        {
            var servicio = new ServicioReportes(CrearGastos());

            Reporte primero = servicio.generarReporte(
                new DateTime(2026, 8, 1),
                new DateTime(2026, 8, 5),
                new[] { "Todas" });

            Reporte segundo = servicio.generarReporte(
                new DateTime(2026, 8, 1),
                new DateTime(2026, 8, 10),
                new[] { "Todas" });

            Assert.AreEqual(1, primero.Id);
            Assert.AreEqual(2, segundo.Id);
        }
    }
}

