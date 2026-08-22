using GastosASalvo.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace GastosASalvo.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class RegistroDeGastosTests
    {
        private RegistroDeGastos _registro = null!;

        [TestInitialize]
        public void PrepararPrueba()
        {
            BaseDatosMemoria.LimpiarDatos();
            _registro = new RegistroDeGastos();
        }

        [TestCleanup]
        public void LimpiarPrueba()
        {
            BaseDatosMemoria.LimpiarDatos();
        }

        [TestMethod]
        public void Registrar_PrimerGasto_AsignaIdUnoYLoAlmacena()
        {
            Gasto resultado = _registro.Registrar(
                new DateTime(2026, 8, 22),
                150,
                "Comida",
                Categoria.Alimentacion);

            Assert.AreEqual(1, resultado.Id);
            Assert.AreSame(
                resultado,
                BaseDatosMemoria.Gastos.Single());
        }

        [TestMethod]
        public void Registrar_VariosGastos_AsignaIdsConsecutivos()
        {
            Gasto primero = _registro.Registrar(
                DateTime.Today,
                100,
                "Primero",
                Categoria.Compras);

            Gasto segundo = _registro.Registrar(
                DateTime.Today,
                200,
                "Segundo",
                Categoria.Transporte);

            Assert.AreEqual(1, primero.Id);
            Assert.AreEqual(2, segundo.Id);
            Assert.HasCount(
                2,
                BaseDatosMemoria.Gastos.ToArray());
        }

        [TestMethod]
        public void Registrar_CantidadNegativa_LanzaExcepcionYNoAlmacena()
        {
            Assert.ThrowsExactly<ArgumentException>(() =>
                _registro.Registrar(
                    DateTime.Today,
                    -1,
                    "Inválido",
                    Categoria.Otros));

            Assert.IsFalse(BaseDatosMemoria.Gastos.Any());
        }

        [TestMethod]
        public void Registrar_CategoriasNulas_UtilizaArregloVacio()
        {
            Gasto resultado = _registro.Registrar(
                DateTime.Today,
                100,
                "Sin categoría",
                null!);

            Assert.IsNotNull(resultado.Categorias);
            Assert.IsEmpty(resultado.Categorias);
        }

        [TestMethod]
        public void Registrar_MultiplesCategorias_LasConserva()
        {
            Categoria[] categorias =
            {
                Categoria.Alimentacion,
                Categoria.Compras
            };

            Gasto resultado = _registro.Registrar(
                DateTime.Today,
                500,
                "Supermercado",
                categorias);

            CollectionAssert.AreEqual(
                categorias,
                resultado.Categorias);
        }

        [TestMethod]
        public void ObtenerCategorias_DevuelveTodasLasCategorias()
        {
            Categoria[] resultado =
                _registro.ObtenerCategorias();

            CollectionAssert.AreEquivalent(
                Enum.GetValues<Categoria>(),
                resultado);
        }
    }
}
