using GastosASalvo.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace GastosASalvo.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class PromedioTests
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
            double cantidad,
            params Categoria[] categorias)
        {
            return new Gasto(
                id,
                new DateTime(2026, 8, id),
                cantidad,
                $"Gasto {id}",
                categorias);
        }

        [TestMethod]
        public void Promedio_SinCategoria_CalculaPromedioGeneral()
        {
            BaseDatosMemoria.AgregarGasto(
                CrearGasto(1, 100, Categoria.Alimentacion));

            BaseDatosMemoria.AgregarGasto(
                CrearGasto(2, 200, Categoria.Transporte));

            BaseDatosMemoria.AgregarGasto(
                CrearGasto(3, 300, Categoria.Compras));

            double resultado = Analiticas.Promedio(null);

            Assert.AreEqual(200d, resultado, 0.001d);
        }

        [TestMethod]
        public void Promedio_ConCategoria_FiltraCorrectamente()
        {
            BaseDatosMemoria.AgregarGasto(
                CrearGasto(1, 100, Categoria.Alimentacion));

            BaseDatosMemoria.AgregarGasto(
                CrearGasto(2, 200, Categoria.Transporte));

            BaseDatosMemoria.AgregarGasto(
                CrearGasto(3, 300, Categoria.Alimentacion));

            double resultado =
                Analiticas.Promedio(Categoria.Alimentacion);

            Assert.AreEqual(200d, resultado, 0.001d);
        }

        [TestMethod]
        public void Promedio_GastoConVariasCategorias_SeIncluye()
        {
            BaseDatosMemoria.AgregarGasto(
                CrearGasto(
                    1,
                    500,
                    Categoria.Alimentacion,
                    Categoria.Compras));

            BaseDatosMemoria.AgregarGasto(
                CrearGasto(2, 100, Categoria.Transporte));

            double resultado =
                Analiticas.Promedio(Categoria.Compras);

            Assert.AreEqual(500d, resultado, 0.001d);
        }

        [TestMethod]
        public void Promedio_SinGastos_DevuelveCero()
        {
            double resultado = Analiticas.Promedio(null);

            Assert.AreEqual(0d, resultado, 0.001d);
        }

        [TestMethod]
        public void Promedio_CategoriaSinGastos_DevuelveCero()
        {
            BaseDatosMemoria.AgregarGasto(
                CrearGasto(1, 100, Categoria.Alimentacion));

            double resultado =
                Analiticas.Promedio(Categoria.Viajes);

            Assert.AreEqual(0d, resultado, 0.001d);
        }
    }
}
