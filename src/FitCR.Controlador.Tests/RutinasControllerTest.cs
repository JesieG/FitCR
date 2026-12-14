using System.Globalization;
using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="RutinasController"/>.
    /// </summary>
    [TestClass]
    public class RutinasControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private RutinasController rutinasController = null!;

        // Maria y Carlos son los dos usuarios de la lista.
        private Usuario Maria => servicioDePrueba.Servicio.Usuarios[0];

        private Usuario Carlos => servicioDePrueba.Servicio.Usuarios[1];

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja a Maria y a Carlos, sin rutinas.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{}", "true"));
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("3", "Carlos", "car3", "car3123", "20", "77.3", "1.6", "{}", "true"));

            rutinasController = new RutinasController(servicioDePrueba.Servicio);
        }

        // Crea una rutina con la vigencia a 30 dias y asignada hoy.
        private static Rutina CrearRutina(string id, string nombre, string idUsuario)
        {
            return new Rutina(
                id,
                nombre,
                idUsuario,
                DateTime.Today.AddDays(30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Agregar una rutina con datos validos devuelve true.
        /// </summary>
        [TestMethod]
        public void AgregarConDatosValidosDebeDevolverTrue()
        {
            // Arrange
            var vigencia = DateTime.Today.AddDays(30);

            // Act
            var resultado = rutinasController.Agregar("Pecho y espalda", Maria, vigencia);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Agregar una rutina la suma a la lista de rutinas.
        /// </summary>
        [TestMethod]
        public void AgregarDebeAgregarLaRutinaALaLista()
        {
            // Act
            rutinasController.Agregar("Pecho y espalda", Maria, DateTime.Today.AddDays(30));

            // Assert
            Assert.AreEqual(1, servicioDePrueba.Servicio.Rutinas.Count);
            Assert.AreEqual("Pecho y espalda", servicioDePrueba.Servicio.Rutinas[0].Nombre);
        }

        /// <summary>
        /// Agregar una rutina se la asigna al usuario.
        /// </summary>
        [TestMethod]
        public void AgregarDebeAsignarLaRutinaAlUsuario()
        {
            // Act
            rutinasController.Agregar("Pecho y espalda", Maria, DateTime.Today.AddDays(30));

            // Assert
            Assert.AreEqual(1, Maria.Rutinas.Count);
            Assert.AreEqual(0, Maria.Rutinas[0]);
        }

        /// <summary>
        /// La rutina nueva recibe el siguiente id al mayor que ya existe.
        /// </summary>
        [TestMethod]
        public void AgregarDebeAsignarElSiguienteIdAlMayor()
        {
            // Arrange
            servicioDePrueba.Servicio.Rutinas.Add(CrearRutina("4", "Piernas", "3"));

            // Act
            rutinasController.Agregar("Pecho y espalda", Maria, DateTime.Today.AddDays(30));

            // Assert
            Assert.AreEqual("5", servicioDePrueba.Servicio.Rutinas[1].Id);
        }

        /// <summary>
        /// Agregar una rutina sin usuario devuelve false.
        /// </summary>
        [TestMethod]
        public void AgregarConUsuarioNullDebeDevolverFalse()
        {
            // Arrange
            Usuario? usuario = null;

            // Act
            var resultado = rutinasController.Agregar("Pecho y espalda", usuario, DateTime.Today.AddDays(30));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Agregar una rutina con el nombre vacio devuelve false.
        /// </summary>
        [TestMethod]
        public void AgregarConNombreVacioDebeDevolverFalse()
        {
            // Act
            var resultado = rutinasController.Agregar(" ", Maria, DateTime.Today.AddDays(30));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Agregar una rutina con una coma en el nombre devuelve false, porque la coma separa las columnas del CSV.
        /// </summary>
        [TestMethod]
        public void AgregarConComaEnElNombreDebeDevolverFalse()
        {
            // Act
            var resultado = rutinasController.Agregar("Pecho, espalda", Maria, DateTime.Today.AddDays(30));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Agregar una rutina con la vigencia en el pasado devuelve false.
        /// </summary>
        [TestMethod]
        public void AgregarConVigenciaPasadaDebeDevolverFalse()
        {
            // Act
            var resultado = rutinasController.Agregar("Pecho y espalda", Maria, DateTime.Today.AddDays(-1));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Agregar una rutina que vence hoy se permite.
        /// </summary>
        [TestMethod]
        public void AgregarConVigenciaDeHoyDebeDevolverTrue()
        {
            // Act
            var resultado = rutinasController.Agregar("Pecho y espalda", Maria, DateTime.Today);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Si no se pueden guardar las rutinas, agregar devuelve false.
        /// </summary>
        [TestMethod]
        public void AgregarSiNoSeGuardanLasRutinasDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.RutinaHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Rutina>>())).Returns(false);

            // Act
            var resultado = rutinasController.Agregar("Pecho y espalda", Maria, DateTime.Today.AddDays(30));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Si no se pueden guardar los usuarios, agregar devuelve false.
        /// </summary>
        [TestMethod]
        public void AgregarSiNoSeGuardanLosUsuariosDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.UsuarioHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Usuario>>())).Returns(false);

            // Act
            var resultado = rutinasController.Agregar("Pecho y espalda", Maria, DateTime.Today.AddDays(30));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Editar sin rutina devuelve false.
        /// </summary>
        [TestMethod]
        public void EditarConRutinaNullDebeDevolverFalse()
        {
            // Arrange
            Rutina? rutina = null;

            // Act
            var resultado = rutinasController.Editar(rutina, "Nuevo", Maria, DateTime.Today.AddDays(10));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Editar sin usuario devuelve false.
        /// </summary>
        [TestMethod]
        public void EditarConUsuarioNullDebeDevolverFalse()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");
            Usuario? usuario = null;

            // Act
            var resultado = rutinasController.Editar(rutina, "Nuevo", usuario, DateTime.Today.AddDays(10));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Editar con un nombre que tiene coma devuelve false.
        /// </summary>
        [TestMethod]
        public void EditarConNombreInvalidoDebeDevolverFalse()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");

            // Act
            var resultado = rutinasController.Editar(rutina, "Nuevo, nombre", Maria, DateTime.Today.AddDays(10));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Editar con el mismo usuario cambia el nombre y la vigencia.
        /// </summary>
        [TestMethod]
        public void EditarConElMismoUsuarioDebeCambiarElNombreYLaVigencia()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");
            var nuevaVigencia = DateTime.Today.AddDays(10);

            // Act
            var resultado = rutinasController.Editar(rutina, "Brazos", Maria, nuevaVigencia);

            // Assert
            Assert.IsTrue(resultado);
            Assert.AreEqual("Brazos", rutina.Nombre);
            Assert.AreEqual(nuevaVigencia, rutina.FechaVigencia);
        }

        /// <summary>
        /// Editar con el mismo usuario no guarda los usuarios.
        /// </summary>
        [TestMethod]
        public void EditarConElMismoUsuarioNoDebeGuardarLosUsuarios()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");

            // Act
            rutinasController.Editar(rutina, "Brazos", Maria, DateTime.Today.AddDays(10));

            // Assert
            servicioDePrueba.UsuarioHandler.Verify(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Usuario>>()), Times.Never);
        }

        /// <summary>
        /// Editar con otro usuario le cambia el dueno a la rutina.
        /// </summary>
        [TestMethod]
        public void EditarConOtroUsuarioDebeCambiarElDuenoDeLaRutina()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");
            Maria.Rutinas.Add(0);

            // Act
            rutinasController.Editar(rutina, "Piernas", Carlos, DateTime.Today.AddDays(10));

            // Assert
            Assert.AreEqual("3", rutina.IdUsuario);
        }

        /// <summary>
        /// Editar con otro usuario le quita la rutina al usuario anterior.
        /// </summary>
        [TestMethod]
        public void EditarConOtroUsuarioDebeQuitarLaRutinaAlUsuarioAnterior()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");
            Maria.Rutinas.Add(0);

            // Act
            rutinasController.Editar(rutina, "Piernas", Carlos, DateTime.Today.AddDays(10));

            // Assert
            Assert.AreEqual(0, Maria.Rutinas.Count);
        }

        /// <summary>
        /// Editar con otro usuario le agrega la rutina al usuario nuevo.
        /// </summary>
        [TestMethod]
        public void EditarConOtroUsuarioDebeAgregarLaRutinaAlUsuarioNuevo()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");
            Maria.Rutinas.Add(0);

            // Act
            rutinasController.Editar(rutina, "Piernas", Carlos, DateTime.Today.AddDays(10));

            // Assert
            Assert.AreEqual(1, Carlos.Rutinas.Count);
            Assert.AreEqual(0, Carlos.Rutinas[0]);
        }

        /// <summary>
        /// Editar con otro usuario anota la fecha de hoy como fecha de asignacion.
        /// </summary>
        [TestMethod]
        public void EditarConOtroUsuarioDebeAnotarLaFechaDeAsignacionDeHoy()
        {
            // Arrange
            var rutina = new Rutina("0", "Piernas", "2", "2027-01-01", "2026-01-01");
            Maria.Rutinas.Add(0);

            // Act
            rutinasController.Editar(rutina, "Piernas", Carlos, DateTime.Today.AddDays(10));

            // Assert
            Assert.AreEqual(DateTime.Today, rutina.FechaAsignacion);
        }

        /// <summary>
        /// Si no se pueden guardar las rutinas, editar devuelve false.
        /// </summary>
        [TestMethod]
        public void EditarSiNoSeGuardaDebeDevolverFalse()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");
            servicioDePrueba.RutinaHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Rutina>>())).Returns(false);

            // Act
            var resultado = rutinasController.Editar(rutina, "Brazos", Maria, DateTime.Today.AddDays(10));

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Eliminar sin rutina devuelve false.
        /// </summary>
        [TestMethod]
        public void EliminarConRutinaNullDebeDevolverFalse()
        {
            // Arrange
            Rutina? rutina = null;

            // Act
            var resultado = rutinasController.Eliminar(rutina);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Eliminar una rutina devuelve true y la quita de la lista.
        /// </summary>
        [TestMethod]
        public void EliminarDebeQuitarLaRutinaDeLaLista()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");
            servicioDePrueba.Servicio.Rutinas.Add(rutina);

            // Act
            var resultado = rutinasController.Eliminar(rutina);

            // Assert
            Assert.IsTrue(resultado);
            Assert.AreEqual(0, servicioDePrueba.Servicio.Rutinas.Count);
        }

        /// <summary>
        /// Eliminar una rutina la quita de la lista del usuario.
        /// </summary>
        [TestMethod]
        public void EliminarDebeQuitarLaRutinaDelUsuario()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");
            servicioDePrueba.Servicio.Rutinas.Add(rutina);
            Maria.Rutinas.Add(0);

            // Act
            rutinasController.Eliminar(rutina);

            // Assert
            Assert.AreEqual(0, Maria.Rutinas.Count);
        }

        /// <summary>
        /// Si no se pueden guardar los datos, eliminar devuelve false.
        /// </summary>
        [TestMethod]
        public void EliminarSiNoSeGuardaDebeDevolverFalse()
        {
            // Arrange
            var rutina = CrearRutina("0", "Piernas", "2");
            servicioDePrueba.Servicio.Rutinas.Add(rutina);
            servicioDePrueba.RutinaHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Rutina>>())).Returns(false);

            // Act
            var resultado = rutinasController.Eliminar(rutina);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Buscar una rutina que existe la devuelve.
        /// </summary>
        [TestMethod]
        public void BuscarRutinaConIdExistenteDebeDevolverLaRutina()
        {
            // Arrange
            servicioDePrueba.Servicio.Rutinas.Add(CrearRutina("7", "Piernas", "2"));

            // Act
            var rutina = rutinasController.BuscarRutina("7");

            // Assert
            Assert.IsNotNull(rutina);
            Assert.AreEqual("Piernas", rutina.Nombre);
        }

        /// <summary>
        /// Buscar una rutina que no existe devuelve null.
        /// </summary>
        [TestMethod]
        public void BuscarRutinaConIdInexistenteDebeDevolverNull()
        {
            // Act
            var rutina = rutinasController.BuscarRutina("99");

            // Assert
            Assert.IsNull(rutina);
        }

        /// <summary>
        /// Buscar un usuario que existe lo devuelve.
        /// </summary>
        [TestMethod]
        public void BuscarUsuarioConIdExistenteDebeDevolverElUsuario()
        {
            // Act
            var usuario = rutinasController.BuscarUsuario("3");

            // Assert
            Assert.IsNotNull(usuario);
            Assert.AreEqual("Carlos", usuario.Nombre);
        }

        /// <summary>
        /// Buscar un usuario que no existe devuelve null.
        /// </summary>
        [TestMethod]
        public void BuscarUsuarioConIdInexistenteDebeDevolverNull()
        {
            // Act
            var usuario = rutinasController.BuscarUsuario("99");

            // Assert
            Assert.IsNull(usuario);
        }

        /// <summary>
        /// El nombre del dueno de una rutina es el nombre del usuario.
        /// </summary>
        [TestMethod]
        public void ObtenerNombreUsuarioConIdExistenteDebeDevolverElNombre()
        {
            // Act
            var nombre = rutinasController.ObtenerNombreUsuario("2");

            // Assert
            Assert.AreEqual("Maria", nombre);
        }

        /// <summary>
        /// Si el dueno de la rutina ya no existe, se devuelve un texto.
        /// </summary>
        [TestMethod]
        public void ObtenerNombreUsuarioConIdInexistenteDebeDevolverSinUsuario()
        {
            // Act
            var nombre = rutinasController.ObtenerNombreUsuario("99");

            // Assert
            Assert.AreEqual("Sin usuario", nombre);
        }
    }
}