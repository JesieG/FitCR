using System.Globalization;
using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="InsigniasController"/>.
    /// </summary>
    [TestClass]
    public class InsigniasControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private InsigniasController insigniasController = null!;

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
            insigniasController = new InsigniasController(servicioDePrueba.Servicio, estadisticasController);
        }

        // La meta de Maria: grasa 20, musculatura 40 y las visitas por mes que se indiquen.
        private void AgregarMeta(string visitasPorMes)
        {
            servicioDePrueba.Servicio.Metas.Add(new Meta("0", "2", "20", "40", visitasPorMes));
        }

        // Una medicion de Maria con la grasa y la musculatura indicadas.
        private void AgregarMedicion(DateTime fecha, string grasa, string musculatura)
        {
            servicioDePrueba.Servicio.Mediciones.Add(
                new Medicion("0", "2", fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), "60", grasa, musculatura));
        }

        // Una visita de Maria en la fecha indicada.
        private void AgregarVisita(string id, DateTime fecha)
        {
            servicioDePrueba.Servicio.Visitas.Add(new Visita(id, "2", fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        // Indica si la lista tiene una insignia con ese nombre.
        private static bool Tiene(List<Insignia> insignias, string nombre)
        {
            return insignias.Any(i => i.Nombre == nombre);
        }

        /// <summary>
        /// Con la grasa en la meta, tiene la insignia de la meta de grasa.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConGrasaEnLaMetaDebeTenerMetaDeGrasa()
        {
            // Arrange
            AgregarMeta("10");
            AgregarMedicion(DateTime.Today, "18", "30");

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsTrue(Tiene(insignias, "Meta de grasa"));
        }

        /// <summary>
        /// Con la grasa sobre la meta, no tiene la insignia de la meta de grasa.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConGrasaSobreLaMetaNoDebeTenerMetaDeGrasa()
        {
            // Arrange
            AgregarMeta("10");
            AgregarMedicion(DateTime.Today, "25", "30");

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsFalse(Tiene(insignias, "Meta de grasa"));
        }

        /// <summary>
        /// Con la musculatura en la meta, tiene la insignia de la meta de musculatura.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConMusculaturaEnLaMetaDebeTenerMetaDeMusculatura()
        {
            // Arrange
            AgregarMeta("10");
            AgregarMedicion(DateTime.Today, "25", "45");

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsTrue(Tiene(insignias, "Meta de musculatura"));
        }

        /// <summary>
        /// Con la musculatura bajo la meta, no tiene la insignia de la meta de musculatura.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConMusculaturaBajoLaMetaNoDebeTenerMetaDeMusculatura()
        {
            // Arrange
            AgregarMeta("10");
            AgregarMedicion(DateTime.Today, "25", "30");

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsFalse(Tiene(insignias, "Meta de musculatura"));
        }

        /// <summary>
        /// Con las visitas de la meta, tiene la insignia de la meta de visitas.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConVisitasEnLaMetaDebeTenerMetaDeVisitas()
        {
            // Arrange
            AgregarMeta("2");
            AgregarVisita("0", DateTime.Today);
            AgregarVisita("1", DateTime.Today.AddDays(-1));

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsTrue(Tiene(insignias, "Meta de visitas"));
        }

        /// <summary>
        /// Con menos visitas que la meta, no tiene la insignia de la meta de visitas.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConPocasVisitasNoDebeTenerMetaDeVisitas()
        {
            // Arrange
            AgregarMeta("10");
            AgregarVisita("0", DateTime.Today);

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsFalse(Tiene(insignias, "Meta de visitas"));
        }

        /// <summary>
        /// Sin meta no hay insignias de logro.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasSinMetaNoDebeTenerInsigniasDeLogro()
        {
            // Arrange
            AgregarMedicion(DateTime.Today, "10", "60");
            AgregarVisita("0", DateTime.Today);

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsFalse(insignias.Any(i => !i.EsDeLaVerguenza));
        }

        /// <summary>
        /// Sin mediciones tiene la insignia de la verguenza de sin progreso.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasSinMedicionesDebeTenerSinProgreso()
        {
            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsTrue(Tiene(insignias, "Sin progreso"));
        }

        /// <summary>
        /// Con la ultima medicion de hace mas de 30 dias tiene la insignia de sin progreso.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConMedicionAntiguaDebeTenerSinProgreso()
        {
            // Arrange
            AgregarMedicion(DateTime.Today.AddDays(-31), "25", "30");

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsTrue(Tiene(insignias, "Sin progreso"));
        }

        /// <summary>
        /// Con una medicion reciente no tiene la insignia de sin progreso.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConMedicionRecienteNoDebeTenerSinProgreso()
        {
            // Arrange
            AgregarMedicion(DateTime.Today, "25", "30");

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsFalse(Tiene(insignias, "Sin progreso"));
        }

        /// <summary>
        /// Con meta y ninguna cumplida tiene la insignia de objetivos sin cumplir.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConMetaYSinLogrosDebeTenerObjetivosSinCumplir()
        {
            // Arrange
            AgregarMeta("50");
            AgregarMedicion(DateTime.Today, "25", "30");

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsTrue(Tiene(insignias, "Objetivos sin cumplir"));
        }

        /// <summary>
        /// Con meta y un logro no tiene la insignia de objetivos sin cumplir.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConMetaYUnLogroNoDebeTenerObjetivosSinCumplir()
        {
            // Arrange
            AgregarMeta("50");
            AgregarMedicion(DateTime.Today, "18", "30");

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsFalse(Tiene(insignias, "Objetivos sin cumplir"));
        }

        /// <summary>
        /// Sin meta no tiene la insignia de objetivos sin cumplir.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasSinMetaNoDebeTenerObjetivosSinCumplir()
        {
            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsFalse(Tiene(insignias, "Objetivos sin cumplir"));
        }

        /// <summary>
        /// Con pocos usuarios en el gimnasio, el usuario siempre esta entre los que menos visitan.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConPocosUsuariosDebeTenerPocaAsistencia()
        {
            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsTrue(Tiene(insignias, "Poca asistencia"));
        }

        /// <summary>
        /// Si hay 10 o mas usuarios con menos visitas, no tiene la insignia de poca asistencia.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasConDiezUsuariosConMenosVisitasNoDebeTenerPocaAsistencia()
        {
            // Arrange
            for (var i = 0; i < 10; i++)
            {
                var numero = 10 + i;
                servicioDePrueba.Servicio.Usuarios.Add(
                    new Usuario(numero.ToString(), "Usuario" + numero, "usu" + numero, "clave" + numero, "30", "70", "1.7", "{}", "true"));
            }

            AgregarVisita("0", DateTime.Today);

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsFalse(Tiene(insignias, "Poca asistencia"));
        }

        /// <summary>
        /// Las insignias de logro van antes que las de la verguenza.
        /// </summary>
        [TestMethod]
        public void ObtenerInsigniasDebeDevolverPrimeroLasDeLogroYDespuesLasDeLaVerguenza()
        {
            // Arrange
            AgregarMeta("50");
            AgregarMedicion(DateTime.Today, "18", "30");

            // Act
            var insignias = insigniasController.ObtenerInsignias(Maria);

            // Assert
            Assert.IsFalse(insignias[0].EsDeLaVerguenza);
            Assert.IsTrue(insignias[insignias.Count - 1].EsDeLaVerguenza);
        }
    }
}