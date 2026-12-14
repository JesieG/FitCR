using System.Globalization;
using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="EstadisticasController"/>.
    /// </summary>
    [TestClass]
    public class EstadisticasControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private EstadisticasController estadisticasController = null!;

        // Maria es el primer usuario de la lista.
        private Usuario Maria => servicioDePrueba.Servicio.Usuarios[0];

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja a Maria y a Carlos, sin visitas.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{5;6}", "true"));
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("3", "Carlos", "car3", "car3123", "20", "77.3", "1.6", "{}", "true"));

            estadisticasController = new EstadisticasController(servicioDePrueba.Servicio);
        }

        // Crea una visita en la fecha indicada.
        private static Visita CrearVisita(string id, string idUsuario, DateTime fecha)
        {
            return new Visita(id, idUsuario, fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        // Agrega usuarios de relleno para poder probar los tops de 10.
        private void AgregarUsuarios(int cantidad)
        {
            for (var i = 0; i < cantidad; i++)
            {
                var numero = 10 + i;
                servicioDePrueba.Servicio.Usuarios.Add(
                    new Usuario(numero.ToString(), "Usuario" + numero, "usu" + numero, "clave" + numero, "30", "70", "1.7", "{}", "true"));
            }
        }

        /// <summary>
        /// Un rango con la fecha inicial antes de la final es valido.
        /// </summary>
        [TestMethod]
        public void RangoValidoConDesdeAntesDeHastaDebeDevolverTrue()
        {
            // Arrange
            var desde = new DateTime(2026, 12, 1);
            var hasta = new DateTime(2026, 12, 10);

            // Act
            var resultado = EstadisticasController.RangoValido(desde, hasta);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Un rango con las dos fechas iguales es valido.
        /// </summary>
        [TestMethod]
        public void RangoValidoConFechasIgualesDebeDevolverTrue()
        {
            // Arrange
            var fecha = new DateTime(2026, 12, 1);

            // Act
            var resultado = EstadisticasController.RangoValido(fecha, fecha);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Un rango con la fecha inicial despues de la final no es valido.
        /// </summary>
        [TestMethod]
        public void RangoValidoConDesdeDespuesDeHastaDebeDevolverFalse()
        {
            // Arrange
            var desde = new DateTime(2026, 12, 10);
            var hasta = new DateTime(2026, 12, 1);

            // Act
            var resultado = EstadisticasController.RangoValido(desde, hasta);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Contar visitas sin visitas devuelve cero.
        /// </summary>
        [TestMethod]
        public void ContarVisitasSinVisitasDebeDevolverCero()
        {
            // Arrange
            var usuario = Maria;

            // Act
            var cantidad = estadisticasController.ContarVisitas(usuario, DateTime.Today.AddDays(-30), DateTime.Today);

            // Assert
            Assert.AreEqual(0, cantidad);
        }

        /// <summary>
        /// Contar visitas solo cuenta las del usuario.
        /// </summary>
        [TestMethod]
        public void ContarVisitasDebeContarSoloLasDelUsuario()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", DateTime.Today));
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("1", "2", DateTime.Today.AddDays(-1)));
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("2", "3", DateTime.Today));

            // Act
            var cantidad = estadisticasController.ContarVisitas(Maria, DateTime.Today.AddDays(-30), DateTime.Today);

            // Assert
            Assert.AreEqual(2, cantidad);
        }

        /// <summary>
        /// Contar visitas solo cuenta las que caen dentro del rango.
        /// </summary>
        [TestMethod]
        public void ContarVisitasDebeContarSoloLasDelRango()
        {
            // Arrange
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", DateTime.Today.AddDays(-10)));
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("1", "2", DateTime.Today.AddDays(-2)));
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("2", "2", DateTime.Today));

            // Act
            var cantidad = estadisticasController.ContarVisitas(Maria, DateTime.Today.AddDays(-3), DateTime.Today);

            // Assert
            Assert.AreEqual(2, cantidad);
        }

        /// <summary>
        /// Contar visitas incluye las que caen justo en el primer y el ultimo dia del rango.
        /// </summary>
        [TestMethod]
        public void ContarVisitasDebeIncluirLosExtremosDelRango()
        {
            // Arrange
            var desde = DateTime.Today.AddDays(-5);
            var hasta = DateTime.Today;
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("0", "2", desde));
            servicioDePrueba.Servicio.Visitas.Add(CrearVisita("1", "2", hasta));

            // Act
            var cantidad = estadisticasController.ContarVisitas(Maria, desde, hasta);

            // Assert
            Assert.AreEqual(2, cantidad);
        }

        /// <summary>
        /// El top de visitantes muestra como maximo 10 usuarios.
        /// </summary>
        [TestMethod]
        public void ObtenerTopVisitantesConMasDeDiezUsuariosDebeDevolverDiez()
        {
            // Arrange
            AgregarUsuarios(12);

            // Act
            var top = estadisticasController.ObtenerTopVisitantes(DateTime.Today.AddDays(-30), DateTime.Today);

            // Assert
            Assert.AreEqual(10, top.Count);
        }

        /// <summary>
        /// El top de visitantes con pocos usuarios muestra a todos.
        /// </summary>
        [TestMethod]
        public void ObtenerTopVisitantesConPocosUsuariosDebeDevolverTodos()
        {
            // Arrange
            var desde = DateTime.Today.AddDays(-30);

            // Act
            var top = estadisticasController.ObtenerTopVisitantes(desde, DateTime.Today);

            // Assert
            Assert.AreEqual(2, top.Count);
        }

        /// <summary>
        /// El top de ausentes muestra como maximo 10 usuarios.
        /// </summary>
        [TestMethod]
        public void ObtenerTopAusentesConMasDeDiezUsuariosDebeDevolverDiez()
        {
            // Arrange
            AgregarUsuarios(12);

            // Act
            var top = estadisticasController.ObtenerTopAusentes(DateTime.Today.AddDays(-30), DateTime.Today);

            // Assert
            Assert.AreEqual(10, top.Count);
        }

        /// <summary>
        /// El top de ausentes con pocos usuarios muestra a todos.
        /// </summary>
        [TestMethod]
        public void ObtenerTopAusentesConPocosUsuariosDebeDevolverTodos()
        {
            // Arrange
            var desde = DateTime.Today.AddDays(-30);

            // Act
            var top = estadisticasController.ObtenerTopAusentes(desde, DateTime.Today);

            // Assert
            Assert.AreEqual(2, top.Count);
        }
    }
}