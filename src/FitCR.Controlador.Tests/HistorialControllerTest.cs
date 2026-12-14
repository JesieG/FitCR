using System.Globalization;
using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="HistorialController"/>.
    /// </summary>
    [TestClass]
    public class HistorialControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private HistorialController historialController = null!;

        // Maria es el primer usuario de la lista.
        private Usuario Maria => servicioDePrueba.Servicio.Usuarios[0];

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja a Maria y a Carlos.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{5;6}", "true"));
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("3", "Carlos", "car3", "car3123", "20", "77.3", "1.6", "{}", "true"));

            historialController = new HistorialController(servicioDePrueba.Servicio);
        }

        // Crea una visita en la fecha indicada.
        private static Visita CrearVisita(string id, string idUsuario, DateTime fecha)
        {
            return new Visita(id, idUsuario, fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Las visitas salen de la mas reciente a la mas antigua.
        /// </summary>
        [TestMethod]
        public void ObtenerVisitasDebeDevolverDeLaMasRecienteALaMasAntigua()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", DateTime.Today.AddDays(-2)));
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("1", "2", DateTime.Today.AddDays(-1)));
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("2", "2", DateTime.Today));

            // Act
            var visitas = historialController.ObtenerVisitas(Maria);

            // Assert
            Assert.AreEqual("2", visitas[0].Id);
            Assert.AreEqual("0", visitas[2].Id);
        }

        /// <summary>
        /// Las visitas del historial son solo las del usuario.
        /// </summary>
        [TestMethod]
        public void ObtenerVisitasDebeDevolverSoloLasDelUsuario()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", DateTime.Today));
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("1", "3", DateTime.Today));

            // Act
            var visitas = historialController.ObtenerVisitas(Maria);

            // Assert
            Assert.AreEqual(1, visitas.Count);
        }

        /// <summary>
        /// Un usuario sin visitas tiene un historial vacio.
        /// </summary>
        [TestMethod]
        public void ObtenerVisitasSinVisitasDebeDevolverListaVacia()
        {
            // Arrange
            var usuario = Maria;

            // Act
            var visitas = historialController.ObtenerVisitas(usuario);

            // Assert
            Assert.AreEqual(0, visitas.Count);
        }
    }
}