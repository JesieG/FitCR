using System.Globalization;
using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="VisitasController"/>.
    /// </summary>
    [TestClass]
    public class VisitasControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private VisitasController visitasController = null!;

        // Maria es el primer usuario de la lista.
        private Usuario Maria => servicioDePrueba.Servicio.Usuarios[0];

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja a Maria, sin visitas.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{5;6}", "true"));

            visitasController = new VisitasController(servicioDePrueba.Servicio);
        }

        // Crea una visita en la fecha indicada.
        private static Visita CrearVisita(string id, string idUsuario, DateTime fecha)
        {
            return new Visita(id, idUsuario, fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Registrar la visita sin usuario devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarVisitaDeHoyConUsuarioNullDebeDevolverFalse()
        {
            // Arrange
            Usuario? usuario = null;

            // Act
            var resultado = visitasController.RegistrarVisitaDeHoy(usuario);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar la visita de un usuario que no ha venido hoy devuelve true.
        /// </summary>
        [TestMethod]
        public void RegistrarVisitaDeHoyConUsuarioValidoDebeDevolverTrue()
        {
            // Arrange
            var usuario = Maria;

            // Act
            var resultado = visitasController.RegistrarVisitaDeHoy(usuario);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// La visita registrada queda con la fecha de hoy y con el usuario.
        /// </summary>
        [TestMethod]
        public void RegistrarVisitaDeHoyDebeAgregarLaVisitaConLaFechaDeHoy()
        {
            // Arrange
            var usuario = Maria;

            // Act
            visitasController.RegistrarVisitaDeHoy(usuario);

            // Assert
            Assert.AreEqual(1, servicioDePrueba.Servicio.Visitas.Count);
            Assert.AreEqual(DateTime.Today, servicioDePrueba.Servicio.Visitas[0].Fecha.Date);
            Assert.AreEqual("2", servicioDePrueba.Servicio.Visitas[0].IdUsuario);
        }

        /// <summary>
        /// La visita nueva recibe el siguiente id al mayor que ya existe.
        /// </summary>
        [TestMethod]
        public void RegistrarVisitaDeHoyDebeAsignarElSiguienteIdAlMayor()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("4", "3", DateTime.Today.AddDays(-1)));

            // Act
            visitasController.RegistrarVisitaDeHoy(Maria);

            // Assert
            Assert.AreEqual("5", servicioDePrueba.Servicio.Visitas[1].Id);
        }

        /// <summary>
        /// Si el usuario ya visito hoy, no se registra otra y devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarVisitaDeHoyConVisitaDeHoyDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", DateTime.Today));

            // Act
            var resultado = visitasController.RegistrarVisitaDeHoy(Maria);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Si el usuario ya visito hoy, no se agrega otra visita.
        /// </summary>
        [TestMethod]
        public void RegistrarVisitaDeHoyConVisitaDeHoyNoDebeAgregarOtraVisita()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", DateTime.Today));

            // Act
            visitasController.RegistrarVisitaDeHoy(Maria);

            // Assert
            Assert.AreEqual(1, servicioDePrueba.Servicio.Visitas.Count);
        }

        /// <summary>
        /// Si el usuario visito ayer pero no hoy, se puede registrar la visita de hoy.
        /// </summary>
        [TestMethod]
        public void RegistrarVisitaDeHoyConVisitaDeAyerDebeDevolverTrue()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", DateTime.Today.AddDays(-1)));

            // Act
            var resultado = visitasController.RegistrarVisitaDeHoy(Maria);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Registrar la visita guarda las visitas una sola vez.
        /// </summary>
        [TestMethod]
        public void RegistrarVisitaDeHoyDebeGuardarLasVisitasUnaVez()
        {
            // Arrange
            var usuario = Maria;

            // Act
            visitasController.RegistrarVisitaDeHoy(usuario);

            // Assert
            servicioDePrueba.VisitaHandler.Verify(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Visita>>()), Times.Once);
        }

        /// <summary>
        /// Si no se pueden guardar las visitas, registrar devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarVisitaDeHoySiNoSeGuardaDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.VisitaHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Visita>>())).Returns(false);

            // Act
            var resultado = visitasController.RegistrarVisitaDeHoy(Maria);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Un usuario con una visita de hoy ya visito hoy.
        /// </summary>
        [TestMethod]
        public void YaVisitoHoyConVisitaDeHoyDebeDevolverTrue()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", DateTime.Today));

            // Act
            var resultado = visitasController.YaVisitoHoy(Maria);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Un usuario que solo visito ayer no ha visitado hoy.
        /// </summary>
        [TestMethod]
        public void YaVisitoHoyConVisitaDeAyerDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", DateTime.Today.AddDays(-1)));

            // Act
            var resultado = visitasController.YaVisitoHoy(Maria);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// La visita de hoy de otro usuario no cuenta.
        /// </summary>
        [TestMethod]
        public void YaVisitoHoyConVisitaDeHoyDeOtroUsuarioDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "3", DateTime.Today));

            // Act
            var resultado = visitasController.YaVisitoHoy(Maria);

            // Assert
            Assert.IsFalse(resultado);
        }
    }
}