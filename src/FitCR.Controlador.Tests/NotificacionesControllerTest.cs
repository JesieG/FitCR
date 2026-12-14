using System.Globalization;
using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="NotificacionesController"/>.
    /// </summary>
    [TestClass]
    public class NotificacionesControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private NotificacionesController notificacionesController = null!;

        // Maria y Carlos son los dos usuarios de la lista.
        private Usuario Maria => servicioDePrueba.Servicio.Usuarios[0];

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja a Maria y a Carlos, sin datos y sin sesion iniciada.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{}", "true"));
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("3", "Carlos", "car3", "car3123", "20", "77.3", "1.6", "{}", "true"));

            var estadisticasController = new EstadisticasController(servicioDePrueba.Servicio);
            var insigniasController = new InsigniasController(servicioDePrueba.Servicio, estadisticasController);
            notificacionesController = new NotificacionesController(servicioDePrueba.Servicio, insigniasController, estadisticasController);
        }

        // Convierte una fecha al texto que usan los archivos CSV.
        private static string Texto(DateTime fecha)
        {
            return fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        // Indica si alguna notificacion contiene ese texto.
        private static bool Contiene(List<Notificacion> notificaciones, string texto)
        {
            return notificaciones.Any(n => n.Mensaje.Contains(texto));
        }

        // Inicia sesion como Maria.
        private void IniciarSesionComoMaria()
        {
            servicioDePrueba.Servicio.PersonaActual = Maria;
        }

        // Inicia sesion como un entrenador.
        private void IniciarSesionComoEntrenador()
        {
            servicioDePrueba.Servicio.PersonaActual = new Entrenador("0", "Luis", "lui1", "lui1123", "gimnasio");
        }

        // Agrega un pago de Maria o de otro usuario con la fecha de vencimiento indicada.
        private void AgregarPago(string id, string idUsuario, DateTime vencimiento)
        {
            servicioDePrueba.Servicio.Pagos.Add(new Pago(id, idUsuario, "25000", Texto(DateTime.Today.AddMonths(-1)), Texto(vencimiento)));
        }

        // Agrega una rutina con la vigencia y la fecha de asignacion indicadas.
        private void AgregarRutina(string id, string idUsuario, DateTime vigencia, DateTime asignacion)
        {
            servicioDePrueba.Servicio.Rutinas.Add(new Rutina(id, "Piernas", idUsuario, Texto(vigencia), Texto(asignacion)));
        }

        // Agrega una medicion de un usuario en la fecha indicada.
        private void AgregarMedicion(string id, string idUsuario, DateTime fecha)
        {
            servicioDePrueba.Servicio.Mediciones.Add(new Medicion(id, idUsuario, Texto(fecha), "60", "25", "35"));
        }

        /// <summary>
        /// Sin sesion iniciada no hay notificaciones.
        /// </summary>
        [TestMethod]
        public void ObtenerNotificacionesSinSesionDebeDevolverListaVacia()
        {
            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.AreEqual(0, notificaciones.Count);
        }

        /// <summary>
        /// Con la sesion de un administrador no hay notificaciones.
        /// </summary>
        [TestMethod]
        public void ObtenerNotificacionesConAdministradorDebeDevolverListaVacia()
        {
            // Arrange
            servicioDePrueba.Servicio.PersonaActual = new Administrador("0", "Admin", "admin0", "admin0123");

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.AreEqual(0, notificaciones.Count);
        }

        /// <summary>
        /// Un usuario sin mediciones recibe la insignia de la verguenza de sin progreso.
        /// </summary>
        [TestMethod]
        public void UsuarioSinMedicionesDebeRecibirInsigniaDeLaVerguenza()
        {
            // Arrange
            IniciarSesionComoMaria();

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "Insignia de la verguenza: Sin progreso"));
        }

        /// <summary>
        /// Un usuario que cumple una meta recibe el aviso de la insignia ganada.
        /// </summary>
        [TestMethod]
        public void UsuarioQueCumpleUnaMetaDebeRecibirInsigniaGanada()
        {
            // Arrange
            IniciarSesionComoMaria();
            servicioDePrueba.Servicio.Metas.Add(new Meta("0", "2", "30", "40", "50"));
            AgregarMedicion("0", "2", DateTime.Today);

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "Has ganado la insignia Meta de grasa"));
        }

        /// <summary>
        /// Un usuario con la mensualidad vencida recibe el aviso de que vencio.
        /// </summary>
        [TestMethod]
        public void UsuarioConMensualidadVencidaDebeRecibirAvisoDeVencida()
        {
            // Arrange
            IniciarSesionComoMaria();
            AgregarPago("0", "2", DateTime.Today.AddDays(-3));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "Tu mensualidad vencio el"));
        }

        /// <summary>
        /// Un usuario con la mensualidad por vencer en los dias de aviso recibe el recordatorio.
        /// </summary>
        [TestMethod]
        public void UsuarioConMensualidadPorVencerDebeRecibirRecordatorio()
        {
            // Arrange
            IniciarSesionComoMaria();
            AgregarPago("0", "2", DateTime.Today.AddDays(3));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "Tu mensualidad vence el"));
        }

        /// <summary>
        /// Un usuario que vence justo en el ultimo dia de aviso recibe el recordatorio.
        /// </summary>
        [TestMethod]
        public void UsuarioConMensualidadQueVenceEnElUltimoDiaDeAvisoDebeRecibirRecordatorio()
        {
            // Arrange
            IniciarSesionComoMaria();
            AgregarPago("0", "2", DateTime.Today.AddDays(PagosController.DiasDeAviso));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "Tu mensualidad vence el"));
        }

        /// <summary>
        /// Un usuario con la mensualidad al dia no recibe aviso de mensualidad.
        /// </summary>
        [TestMethod]
        public void UsuarioConMensualidadAlDiaNoDebeRecibirAvisoDeMensualidad()
        {
            // Arrange
            IniciarSesionComoMaria();
            AgregarPago("0", "2", DateTime.Today.AddDays(20));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsFalse(Contiene(notificaciones, "mensualidad"));
        }

        /// <summary>
        /// Un usuario que nunca ha pagado no recibe aviso de mensualidad.
        /// </summary>
        [TestMethod]
        public void UsuarioQueNuncaHaPagadoNoDebeRecibirAvisoDeMensualidad()
        {
            // Arrange
            IniciarSesionComoMaria();

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsFalse(Contiene(notificaciones, "mensualidad"));
        }

        /// <summary>
        /// El aviso usa el pago que vence mas adelante y no el mas viejo.
        /// </summary>
        [TestMethod]
        public void AvisoDeMensualidadDebeUsarElPagoQueVenceMasAdelante()
        {
            // Arrange
            IniciarSesionComoMaria();
            AgregarPago("0", "2", DateTime.Today.AddDays(-40));
            AgregarPago("1", "2", DateTime.Today.AddDays(20));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsFalse(Contiene(notificaciones, "mensualidad"));
        }

        /// <summary>
        /// Los pagos de otro usuario no generan aviso.
        /// </summary>
        [TestMethod]
        public void UsuarioNoDebeRecibirAvisoDeMensualidadPorPagosDeOtros()
        {
            // Arrange
            IniciarSesionComoMaria();
            AgregarPago("0", "3", DateTime.Today.AddDays(-3));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsFalse(Contiene(notificaciones, "mensualidad"));
        }

        /// <summary>
        /// Una rutina asignada hoy al usuario genera el aviso de rutina nueva.
        /// </summary>
        [TestMethod]
        public void UsuarioConRutinaAsignadaHoyDebeRecibirAvisoDeRutinaNueva()
        {
            // Arrange
            IniciarSesionComoMaria();
            AgregarRutina("0", "2", DateTime.Today.AddDays(30), DateTime.Today);

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "Nueva rutina agregada: Piernas"));
        }

        /// <summary>
        /// Una rutina asignada hace mas de siete dias ya no es nueva.
        /// </summary>
        [TestMethod]
        public void UsuarioConRutinaAsignadaHaceOchoDiasNoDebeRecibirAvisoDeRutinaNueva()
        {
            // Arrange
            IniciarSesionComoMaria();
            AgregarRutina("0", "2", DateTime.Today.AddDays(30), DateTime.Today.AddDays(-8));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsFalse(Contiene(notificaciones, "Nueva rutina agregada"));
        }

        /// <summary>
        /// Una rutina de otro usuario no genera aviso de rutina nueva.
        /// </summary>
        [TestMethod]
        public void UsuarioNoDebeRecibirAvisoDeRutinasDeOtros()
        {
            // Arrange
            IniciarSesionComoMaria();
            AgregarRutina("0", "3", DateTime.Today.AddDays(30), DateTime.Today);

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsFalse(Contiene(notificaciones, "Nueva rutina agregada"));
        }

        /// <summary>
        /// Con cinco visitas en la semana se avisa que hay que descansar.
        /// </summary>
        [TestMethod]
        public void UsuarioConCincoVisitasEnLaSemanaDebeRecibirAvisoDeDescanso()
        {
            // Arrange
            IniciarSesionComoMaria();
            for (var i = 0; i < 5; i++)
            {
                servicioDePrueba.Servicio.Visitas.Add(new Visita(i.ToString(), "2", Texto(DateTime.Today)));
            }

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "Descansa esta semana"));
        }

        /// <summary>
        /// Con cuatro visitas en la semana no se avisa que hay que descansar.
        /// </summary>
        [TestMethod]
        public void UsuarioConCuatroVisitasEnLaSemanaNoDebeRecibirAvisoDeDescanso()
        {
            // Arrange
            IniciarSesionComoMaria();
            for (var i = 0; i < 4; i++)
            {
                servicioDePrueba.Servicio.Visitas.Add(new Visita(i.ToString(), "2", Texto(DateTime.Today)));
            }

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsFalse(Contiene(notificaciones, "Descansa esta semana"));
        }

        /// <summary>
        /// El entrenador recibe el aviso de los usuarios que todavia no tienen mediciones.
        /// </summary>
        [TestMethod]
        public void EntrenadorDebeRecibirAvisoDeUsuariosSinMediciones()
        {
            // Arrange
            IniciarSesionComoEntrenador();

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.AreEqual(2, notificaciones.Count);
            Assert.IsTrue(Contiene(notificaciones, "Maria todavia no tiene mediciones."));
            Assert.IsTrue(Contiene(notificaciones, "Carlos todavia no tiene mediciones."));
        }

        /// <summary>
        /// El entrenador recibe el aviso de una rutina que vence en los proximos dias.
        /// </summary>
        [TestMethod]
        public void EntrenadorDebeRecibirAvisoDeRutinaPorVencer()
        {
            // Arrange
            IniciarSesionComoEntrenador();
            AgregarRutina("0", "2", DateTime.Today.AddDays(3), DateTime.Today.AddDays(-20));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "La rutina Piernas de Maria vence el"));
        }

        /// <summary>
        /// Una rutina que vence hoy tambien se avisa.
        /// </summary>
        [TestMethod]
        public void EntrenadorDebeRecibirAvisoDeRutinaQueVenceHoy()
        {
            // Arrange
            IniciarSesionComoEntrenador();
            AgregarRutina("0", "2", DateTime.Today, DateTime.Today.AddDays(-20));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "La rutina Piernas de Maria vence el"));
        }

        /// <summary>
        /// Una rutina que vence en mas de siete dias todavia no se avisa.
        /// </summary>
        [TestMethod]
        public void EntrenadorNoDebeRecibirAvisoDeRutinaQueVenceDentroDeDiezDias()
        {
            // Arrange
            IniciarSesionComoEntrenador();
            AgregarRutina("0", "2", DateTime.Today.AddDays(10), DateTime.Today.AddDays(-20));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsFalse(Contiene(notificaciones, "La rutina"));
        }

        /// <summary>
        /// Una rutina que ya vencio no se avisa.
        /// </summary>
        [TestMethod]
        public void EntrenadorNoDebeRecibirAvisoDeRutinaYaVencida()
        {
            // Arrange
            IniciarSesionComoEntrenador();
            AgregarRutina("0", "2", DateTime.Today.AddDays(-1), DateTime.Today.AddDays(-20));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsFalse(Contiene(notificaciones, "La rutina"));
        }

        /// <summary>
        /// Si el dueno de la rutina ya no existe, el aviso usa un texto en lugar del nombre.
        /// </summary>
        [TestMethod]
        public void EntrenadorDebeVerUnUsuarioCuandoElDuenoDeLaRutinaNoExiste()
        {
            // Arrange
            IniciarSesionComoEntrenador();
            AgregarRutina("0", "99", DateTime.Today.AddDays(3), DateTime.Today.AddDays(-20));

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.IsTrue(Contiene(notificaciones, "La rutina Piernas de un usuario vence el"));
        }

        /// <summary>
        /// El entrenador recibe el aviso de una medicion que toca en los proximos dias.
        /// </summary>
        [TestMethod]
        public void EntrenadorDebeRecibirAvisoDeMedicionCercana()
        {
            // Arrange
            IniciarSesionComoEntrenador();
            AgregarMedicion("0", "2", DateTime.Today.AddDays(-25));
            AgregarMedicion("1", "3", DateTime.Today);

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.AreEqual(1, notificaciones.Count);
            Assert.IsTrue(Contiene(notificaciones, "A Maria le toca una medicion el"));
        }

        /// <summary>
        /// Una medicion que toca en mas de siete dias todavia no se avisa.
        /// </summary>
        [TestMethod]
        public void EntrenadorNoDebeRecibirAvisoDeMedicionReciente()
        {
            // Arrange
            IniciarSesionComoEntrenador();
            AgregarMedicion("0", "2", DateTime.Today);
            AgregarMedicion("1", "3", DateTime.Today);

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.AreEqual(0, notificaciones.Count);
        }

        /// <summary>
        /// El aviso de medicion usa la medicion mas reciente del usuario.
        /// </summary>
        [TestMethod]
        public void AvisoDeMedicionDebeUsarLaMedicionMasReciente()
        {
            // Arrange
            IniciarSesionComoEntrenador();
            AgregarMedicion("0", "2", DateTime.Today.AddDays(-60));
            AgregarMedicion("1", "2", DateTime.Today);
            AgregarMedicion("2", "3", DateTime.Today);

            // Act
            var notificaciones = notificacionesController.ObtenerNotificaciones();

            // Assert
            Assert.AreEqual(0, notificaciones.Count);
        }
    }
}