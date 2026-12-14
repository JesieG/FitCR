using System.Globalization;
using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="MedicionesController"/>.
    /// </summary>
    [TestClass]
    public class MedicionesControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private MedicionesController medicionesController = null!;

        // Maria es el primer usuario de la lista.
        private Usuario Maria => servicioDePrueba.Servicio.Usuarios[0];

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja a Maria, sin mediciones.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{5;6}", "true"));

            medicionesController = new MedicionesController(servicioDePrueba.Servicio);
        }

        // Crea una medicion con peso 60, grasa 25 y musculatura 35.
        private static Medicion CrearMedicion(string id, string idUsuario, DateTime fecha)
        {
            return new Medicion(id, idUsuario, fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), "60", "25", "35");
        }

        /// <summary>
        /// Registrar una medicion con datos validos devuelve true.
        /// </summary>
        [TestMethod]
        public void RegistrarConDatosValidosDebeDevolverTrue()
        {
            // Arrange
            var usuario = Maria;

            // Act
            var resultado = medicionesController.Registrar(usuario, DateTime.Today, "60", "25", "35");

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Registrar agrega la medicion a la lista con los datos del usuario.
        /// </summary>
        [TestMethod]
        public void RegistrarDebeAgregarLaMedicionALaLista()
        {
            // Act
            medicionesController.Registrar(Maria, DateTime.Today, "60", "25", "35");

            // Assert
            Assert.AreEqual(1, servicioDePrueba.Servicio.Mediciones.Count);
            Assert.AreEqual("2", servicioDePrueba.Servicio.Mediciones[0].IdUsuario);
            Assert.AreEqual(60.0, servicioDePrueba.Servicio.Mediciones[0].Peso, 0.0001);
        }

        /// <summary>
        /// La medicion nueva recibe el siguiente id al mayor que ya existe.
        /// </summary>
        [TestMethod]
        public void RegistrarDebeAsignarElSiguienteIdAlMayor()
        {
            // Arrange
            servicioDePrueba.Servicio.Mediciones.Add(CrearMedicion("3", "9", DateTime.Today.AddDays(-20)));

            // Act
            medicionesController.Registrar(Maria, DateTime.Today, "60", "25", "35");

            // Assert
            Assert.AreEqual("4", servicioDePrueba.Servicio.Mediciones[1].Id);
        }

        /// <summary>
        /// Registrar sin usuario devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConUsuarioNullDebeDevolverFalse()
        {
            // Arrange
            Usuario? usuario = null;

            // Act
            var resultado = medicionesController.Registrar(usuario, DateTime.Today, "60", "25", "35");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una fecha futura devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConFechaFuturaDebeDevolverFalse()
        {
            // Arrange
            var manana = DateTime.Today.AddDays(1);

            // Act
            var resultado = medicionesController.Registrar(Maria, manana, "60", "25", "35");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con un peso que no es numero devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConPesoNoNumericoDebeDevolverFalse()
        {
            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today, "abc", "25", "35");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con un peso de cero devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConPesoCeroDebeDevolverFalse()
        {
            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today, "0", "25", "35");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una grasa que no es numero devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConGrasaNoNumericaDebeDevolverFalse()
        {
            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today, "60", "abc", "35");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una grasa mayor a 100 devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConGrasaMayorACienDebeDevolverFalse()
        {
            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today, "60", "101", "35");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una musculatura de cero devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConMusculaturaCeroDebeDevolverFalse()
        {
            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today, "60", "25", "0");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una musculatura mayor a 100 devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConMusculaturaMayorACienDebeDevolverFalse()
        {
            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today, "60", "25", "101");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// No se permite una fecha anterior a la de la ultima medicion del usuario.
        /// </summary>
        [TestMethod]
        public void RegistrarConFechaAnteriorALaUltimaMedicionDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.Servicio.Mediciones.Add(CrearMedicion("0", "2", DateTime.Today.AddDays(-5)));

            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today.AddDays(-10), "60", "25", "35");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Se permite una fecha igual a la de la ultima medicion del usuario.
        /// </summary>
        [TestMethod]
        public void RegistrarConFechaIgualALaUltimaMedicionDebeDevolverTrue()
        {
            // Arrange
            var fecha = DateTime.Today.AddDays(-5);
            servicioDePrueba.Servicio.Mediciones.Add(CrearMedicion("0", "2", fecha));

            // Act
            var resultado = medicionesController.Registrar(Maria, fecha, "60", "25", "35");

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// La ultima medicion de otro usuario no limita la fecha.
        /// </summary>
        [TestMethod]
        public void RegistrarNoDebeUsarLasMedicionesDeOtrosUsuarios()
        {
            // Arrange
            servicioDePrueba.Servicio.Mediciones.Add(CrearMedicion("0", "9", DateTime.Today));

            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today.AddDays(-10), "60", "25", "35");

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// El peso se acepta con coma como separador decimal.
        /// </summary>
        [TestMethod]
        public void RegistrarConPesoConComaDecimalDebeAceptarlo()
        {
            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today, "60,5", "25", "35");

            // Assert
            Assert.IsTrue(resultado);
            Assert.AreEqual(60.5, servicioDePrueba.Servicio.Mediciones[0].Peso, 0.0001);
        }

        /// <summary>
        /// Registrar guarda las mediciones una sola vez.
        /// </summary>
        [TestMethod]
        public void RegistrarDebeGuardarLasMedicionesUnaVez()
        {
            // Act
            medicionesController.Registrar(Maria, DateTime.Today, "60", "25", "35");

            // Assert
            servicioDePrueba.MedicionHandler.Verify(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Medicion>>()), Times.Once);
        }

        /// <summary>
        /// Si no se pueden guardar las mediciones, registrar devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarSiNoSeGuardaDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.MedicionHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Medicion>>())).Returns(false);

            // Act
            var resultado = medicionesController.Registrar(Maria, DateTime.Today, "60", "25", "35");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// El IMC de una medicion usa el peso medido y la estatura del usuario.
        /// </summary>
        [TestMethod]
        public void CalcularImcDebeUsarElPesoDeLaMedicionYLaEstaturaDelUsuario()
        {
            // Arrange
            var medicion = new Medicion("0", "2", "2026-12-01", "70", "25", "35");

            // Act
            var imc = MedicionesController.CalcularImc(Maria, medicion);

            // Assert
            Assert.AreEqual(70 / (1.63 * 1.63), imc, 0.0001);
        }
    }
}