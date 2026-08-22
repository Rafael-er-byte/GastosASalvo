using GastosASalvo.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace GastosASalvo.Tests
{
    [TestClass]
    public class ServicioConsultaGastosTests
    {
        private static Gasto[] CrearGastos()
        {
            return new[]
            {
                new Gasto(
                    1, new DateTime(2026, 8, 3, 15, 0, 0), 100,
                    "Comida", new[] { Categoria.Alimentacion }),
                new Gasto(
                    2, new DateTime(2026, 8, 1, 8, 0, 0), 200,
                    "Camión", new[] { Categoria.Transporte }),
                new Gasto(
                    3, new DateTime(2026, 8, 5, 20, 0, 0), 300,
                    "Supermercado",
                    new[] { Categoria.Alimentacion, Categoria.Compras }),
                new Gasto(
                    4, new DateTime(2026, 8, 10), 400,
                    "Viaje", new[] { Categoria.Viajes })
            };
        }

        [TestMethod]
        public void SinFiltros_DevuelveTodosOrdenadosAscendente()
        {
            var servicio = new ServicioConsultaGastos(CrearGastos());

            Gasto[] resultado = servicio.verGastosPorFiltro(
                null, null, null, "ASC");

            CollectionAssert.AreEqual(
                new[] { 2, 1, 3, 4 },
                resultado.Select(gasto => gasto.Id).ToArray());
        }

        [TestMethod]
        public void Fechas_ConsideraElRangoInclusivo()
        {
            var servicio = new ServicioConsultaGastos(CrearGastos());

            Gasto[] resultado = servicio.verGastosPorFiltro(
                new DateTime(2026, 8, 3),
                new DateTime(2026, 8, 5),
                null,
                "ASC");

            CollectionAssert.AreEqual(
                new[] { 1, 3 },
                resultado.Select(gasto => gasto.Id).ToArray());
        }

        [TestMethod]
        public void CategoriaConAcento_FiltraCorrectamente()
        {
            var servicio = new ServicioConsultaGastos(CrearGastos());

            Gasto[] resultado = servicio.verGastosPorFiltro(
                null, null, new[] { "Alimentación" }, "ASC");

            CollectionAssert.AreEqual(
                new[] { 1, 3 },
                resultado.Select(gasto => gasto.Id).ToArray());
        }

        [TestMethod]
        public void VariasCategorias_UsaCoincidenciaConCualquiera()
        {
            var servicio = new ServicioConsultaGastos(CrearGastos());

            Gasto[] resultado = servicio.verGastosPorFiltro(
                null,
                null,
                new[] { "Transporte", "Viajes" },
                "DES");

            CollectionAssert.AreEqual(
                new[] { 4, 2 },
                resultado.Select(gasto => gasto.Id).ToArray());
        }

        [TestMethod]
        public void OrdenDescendente_DevuelveFechasDeMayorAMenor()
        {
            var servicio = new ServicioConsultaGastos(CrearGastos());

            Gasto[] resultado = servicio.verGastosPorFiltro(
                null, null, new[] { "Todas" }, "DES");

            CollectionAssert.AreEqual(
                new[] { 4, 3, 1, 2 },
                resultado.Select(gasto => gasto.Id).ToArray());
        }

        [TestMethod]
        public void FechaFinalAnterior_LanzaExcepcion()
        {
            var servicio = new ServicioConsultaGastos(CrearGastos());

            Assert.ThrowsExactly<ArgumentException>(() =>
                servicio.verGastosPorFiltro(
                    new DateTime(2026, 8, 5),
                    new DateTime(2026, 8, 1),
                    null,
                    "ASC"));
        }

        [TestMethod]
        public void OrdenInvalido_LanzaExcepcion()
        {
            var servicio = new ServicioConsultaGastos(CrearGastos());

            Assert.ThrowsExactly<ArgumentException>(() =>
                servicio.verGastosPorFiltro(
                    null, null, null, "OTRO"));
        }

        [TestMethod]
        public void VerCategorias_DevuelveTodasLasCategoriasDisponibles()
        {
            var servicio = new ServicioConsultaGastos(CrearGastos());

            Categoria[] resultado = servicio.verCategorias();

            CollectionAssert.AreEqual(
                Enum.GetValues<Categoria>(),
                resultado);
            Assert.HasCount(12, resultado);
        }
    }
}
