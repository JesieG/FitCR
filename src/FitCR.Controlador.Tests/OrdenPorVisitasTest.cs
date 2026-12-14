using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="OrdenPorVisitas"/>.
    /// </summary>
    [TestClass]
    public class OrdenPorVisitasTest
    {
        private OrdenPorVisitas orden = null!;

        /// <summary>
        /// Se ejecuta antes de cada prueba y crea el orden.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            orden = new OrdenPorVisitas();
        }

        /// <summary>
        /// El que tiene mas visitas va antes.
        /// </summary>
        [TestMethod]
        public void CompareConMasVisitasDebeIrAntes()
        {
            // Arrange
            var conMas = new VisitasPorUsuario("Maria", 8);
            var conMenos = new VisitasPorUsuario("Carlos", 3);

            // Act
            var resultado = orden.Compare(conMas, conMenos);

            // Assert
            Assert.IsTrue(resultado < 0);
        }

        /// <summary>
        /// El que tiene menos visitas va despues.
        /// </summary>
        [TestMethod]
        public void CompareConMenosVisitasDebeIrDespues()
        {
            // Arrange
            var conMas = new VisitasPorUsuario("Maria", 8);
            var conMenos = new VisitasPorUsuario("Carlos", 3);

            // Act
            var resultado = orden.Compare(conMenos, conMas);

            // Assert
            Assert.IsTrue(resultado > 0);
        }

        /// <summary>
        /// Si empatan en visitas, va antes el nombre que sale primero en el abecedario.
        /// </summary>
        [TestMethod]
        public void CompareConEmpateDebeOrdenarPorNombre()
        {
            // Arrange
            var ana = new VisitasPorUsuario("Ana", 5);
            var beto = new VisitasPorUsuario("Beto", 5);

            // Act
            var resultado = orden.Compare(ana, beto);

            // Assert
            Assert.IsTrue(resultado < 0);
        }

        /// <summary>
        /// Al desempatar por nombre no importan las mayusculas.
        /// </summary>
        [TestMethod]
        public void CompareConEmpateDebeIgnorarMayusculas()
        {
            // Arrange
            var minuscula = new VisitasPorUsuario("ana", 5);
            var mayuscula = new VisitasPorUsuario("Ana", 5);

            // Act
            var resultado = orden.Compare(minuscula, mayuscula);

            // Assert
            Assert.AreEqual(0, resultado);
        }

        /// <summary>
        /// Si el primero es null, se devuelve cero.
        /// </summary>
        [TestMethod]
        public void CompareConPrimeroNullDebeDevolverCero()
        {
            // Arrange
            VisitasPorUsuario? primero = null;
            var segundo = new VisitasPorUsuario("Maria", 8);

            // Act
            var resultado = orden.Compare(primero, segundo);

            // Assert
            Assert.AreEqual(0, resultado);
        }

        /// <summary>
        /// Si el segundo es null, se devuelve cero.
        /// </summary>
        [TestMethod]
        public void CompareConSegundoNullDebeDevolverCero()
        {
            // Arrange
            var primero = new VisitasPorUsuario("Maria", 8);
            VisitasPorUsuario? segundo = null;

            // Act
            var resultado = orden.Compare(primero, segundo);

            // Assert
            Assert.AreEqual(0, resultado);
        }

        /// <summary>
        /// Una lista ordenada con este orden queda de mayor a menor cantidad de visitas.
        /// </summary>
        [TestMethod]
        public void SortDebeOrdenarDeMayorAMenorCantidad()
        {
            // Arrange
            var lista = new List<VisitasPorUsuario>
            {
                new VisitasPorUsuario("Carlos", 3),
                new VisitasPorUsuario("Maria", 8),
                new VisitasPorUsuario("Beto", 3),
            };

            // Act
            lista.Sort(orden);

            // Assert
            Assert.AreEqual("Maria", lista[0].Nombre);
            Assert.AreEqual("Beto", lista[1].Nombre);
            Assert.AreEqual("Carlos", lista[2].Nombre);
        }
    }
}