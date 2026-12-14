using System.Globalization;
using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="ObjetivosController"/>.
    /// </summary>
    [TestClass]
    public class ObjetivosControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private ObjetivosController objetivosController = null!;

        // Los 30 dias que terminan hoy.
        private readonly DateTime desde = DateTime.Today.AddDays(-29);
        private readonly DateTime hasta = DateTime.Today;

        // Maria es el primer usuario de la lista.
        private Usuario Maria => servicioDePrueba.Servicio.Usuarios[0];

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja a Maria, sin metas, visitas ni mediciones.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{}", "true"));

            var estadisticasController = new EstadisticasController(servicioDePrueba.Servicio);
            objetivosController = new ObjetivosController(servicioDePrueba.Servicio, estadisticasController);
        }

        // La meta de Maria: grasa 20, musculatura 40 y las visitas por mes que se indiquen.
        private void AgregarMeta(string visitasPorMes)
        {
            servicioDePrueba.Servicio.Metas.Add(new Meta("0", "2", "20", "40", visitasPorMes));
        }

        // Una medicion de un usuario con la grasa y la musculatura indicadas.
        private void AgregarMedicion(string id, string idUsuario, DateTime fecha, string grasa, string musculatura)
        {
            servicioDePrueba.Servicio.Mediciones.Add(
                new Medicion(id, idUsuario, fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), "60", grasa, musculatura));
        }

        // Una visita de Maria en la fecha indicada.
        private void AgregarVisita(string id, DateTime fecha)
        {
            servicioDePrueba.Servicio.Visitas.Add(new Visita(id, "2", fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        /// <summary>
        /// Sin meta, la lista de progreso queda vacia.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoSinMetaDebeDevolverListaVacia()
        {
            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual(0, progreso.Count);
        }

        /// <summary>
        /// Con meta, el progreso tiene tres objetivos: grasa, musculatura y visitas.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoConMetaDebeDevolverTresObjetivos()
        {
            // Arrange
            AgregarMeta("2");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual(3, progreso.Count);
        }

        /// <summary>
        /// Sin mediciones, la grasa queda sin mediciones.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoSinMedicionesLaGrasaDebeEstarSinMediciones()
        {
            // Arrange
            AgregarMeta("2");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Sin mediciones", progreso[0].Estado);
            Assert.IsNull(progreso[0].ValorInicial);
        }

        /// <summary>
        /// Sin mediciones, la musculatura queda sin mediciones.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoSinMedicionesLaMusculaturaDebeEstarSinMediciones()
        {
            // Arrange
            AgregarMeta("2");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Sin mediciones", progreso[1].Estado);
        }

        /// <summary>
        /// Con la grasa en la meta, el objetivo esta cumplido.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoConGrasaEnLaMetaDebeEstarCumplida()
        {
            // Arrange
            AgregarMeta("2");
            AgregarMedicion("0", "2", DateTime.Today, "15", "30");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Cumplida", progreso[0].Estado);
        }

        /// <summary>
        /// Con la grasa bajando sin llegar a la meta, el objetivo esta en progreso.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoConGrasaBajandoDebeEstarEnProgreso()
        {
            // Arrange
            AgregarMeta("2");
            AgregarMedicion("0", "2", DateTime.Today.AddDays(-20), "30", "30");
            AgregarMedicion("1", "2", DateTime.Today.AddDays(-1), "25", "30");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("En progreso", progreso[0].Estado);
        }

        /// <summary>
        /// Con la grasa subiendo, el objetivo no mejora.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoConGrasaSubiendoDebeEstarSinMejora()
        {
            // Arrange
            AgregarMeta("2");
            AgregarMedicion("0", "2", DateTime.Today.AddDays(-20), "25", "30");
            AgregarMedicion("1", "2", DateTime.Today.AddDays(-1), "30", "30");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Sin mejora", progreso[0].Estado);
        }

        /// <summary>
        /// Con la musculatura en la meta, el objetivo esta cumplido.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoConMusculaturaEnLaMetaDebeEstarCumplida()
        {
            // Arrange
            AgregarMeta("2");
            AgregarMedicion("0", "2", DateTime.Today, "25", "45");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Cumplida", progreso[1].Estado);
        }

        /// <summary>
        /// Con la musculatura subiendo sin llegar a la meta, el objetivo esta en progreso.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoConMusculaturaSubiendoDebeEstarEnProgreso()
        {
            // Arrange
            AgregarMeta("2");
            AgregarMedicion("0", "2", DateTime.Today.AddDays(-20), "25", "30");
            AgregarMedicion("1", "2", DateTime.Today.AddDays(-1), "25", "35");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("En progreso", progreso[1].Estado);
        }

        /// <summary>
        /// Con la musculatura bajando, el objetivo no mejora.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoConMusculaturaBajandoDebeEstarSinMejora()
        {
            // Arrange
            AgregarMeta("2");
            AgregarMedicion("0", "2", DateTime.Today.AddDays(-20), "25", "35");
            AgregarMedicion("1", "2", DateTime.Today.AddDays(-1), "25", "30");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Sin mejora", progreso[1].Estado);
        }

        /// <summary>
        /// El progreso usa la primera y la ultima medicion del rango.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoDebeUsarLaPrimeraYLaUltimaMedicionDelRango()
        {
            // Arrange
            AgregarMeta("2");
            AgregarMedicion("0", "2", DateTime.Today.AddDays(-20), "30", "30");
            AgregarMedicion("1", "2", DateTime.Today.AddDays(-10), "28", "30");
            AgregarMedicion("2", "2", DateTime.Today.AddDays(-1), "25", "30");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual(30.0, progreso[0].ValorInicial);
            Assert.AreEqual(25.0, progreso[0].ValorFinal);
            Assert.AreEqual(-5.0, progreso[0].Cambio);
        }

        /// <summary>
        /// Las mediciones fuera del rango no se toman en cuenta.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoNoDebeUsarMedicionesFueraDelRango()
        {
            // Arrange
            AgregarMeta("2");
            AgregarMedicion("0", "2", DateTime.Today.AddDays(-60), "15", "45");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Sin mediciones", progreso[0].Estado);
        }

        /// <summary>
        /// Las mediciones de otros usuarios no se toman en cuenta.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoNoDebeUsarMedicionesDeOtrosUsuarios()
        {
            // Arrange
            AgregarMeta("2");
            AgregarMedicion("0", "9", DateTime.Today, "15", "45");

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Sin mediciones", progreso[0].Estado);
        }

        /// <summary>
        /// Con el promedio de visitas en la meta, el objetivo esta cumplido.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoConVisitasEnLaMetaDebeEstarCumplida()
        {
            // Arrange
            AgregarMeta("2");
            AgregarVisita("0", DateTime.Today);
            AgregarVisita("1", DateTime.Today.AddDays(-1));

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Cumplida", progreso[2].Estado);
        }

        /// <summary>
        /// Con el promedio de visitas bajo la meta, el objetivo esta por debajo.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoConPocasVisitasDebeEstarPorDebajo()
        {
            // Arrange
            AgregarMeta("10");
            AgregarVisita("0", DateTime.Today);

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desde, hasta);

            // Assert
            Assert.AreEqual("Por debajo", progreso[2].Estado);
        }

        /// <summary>
        /// El promedio de visitas se calcula por mes, aunque el rango sea mas corto.
        /// </summary>
        [TestMethod]
        public void ObtenerProgresoDebeCalcularElPromedioDeVisitasPorMes()
        {
            // Arrange
            AgregarMeta("2");
            AgregarVisita("0", DateTime.Today);
            AgregarVisita("1", DateTime.Today.AddDays(-1));
            AgregarVisita("2", DateTime.Today.AddDays(-2));
            var desdeQuinceDias = DateTime.Today.AddDays(-14);

            // Act
            var progreso = objetivosController.ObtenerProgreso(Maria, desdeQuinceDias, hasta);

            // Assert
            Assert.AreEqual(6.0, progreso[2].ValorFinal ?? 0, 0.0001);
        }
    }
}