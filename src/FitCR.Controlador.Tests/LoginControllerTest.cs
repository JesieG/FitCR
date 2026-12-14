using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="LoginController"/>.
    /// </summary>
    [TestClass]
    public class LoginControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private LoginController loginController = null!;

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja un usuario activo, uno desactivado y un administrador.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{5;6}", "true"));
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("3", "Carlos", "car3", "car3123", "20", "77.3", "1.6", "{}", "false"));
            servicioDePrueba.Servicio.Administradores.Add(new Administrador("0", "Administrador Fit.CR", "admin0", "admin0123"));

            loginController = new LoginController(servicioDePrueba.Servicio);
        }

        /// <summary>
        /// El login con datos correctos devuelve true.
        /// </summary>
        [TestMethod]
        public void LoginConDatosCorrectosDebeDevolverTrue()
        {
            // Arrange
            var nombreUsuario = "mar2";
            var contrasena = "mar2123";

            // Act
            var resultado = loginController.Login(nombreUsuario, contrasena);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// El login con datos correctos guarda a la persona que entro.
        /// </summary>
        [TestMethod]
        public void LoginConDatosCorrectosDebeGuardarLaPersonaActual()
        {
            // Arrange
            var nombreUsuario = "mar2";
            var contrasena = "mar2123";

            // Act
            loginController.Login(nombreUsuario, contrasena);

            // Assert
            Assert.AreEqual("2", servicioDePrueba.Servicio.PersonaActual?.Id);
        }

        /// <summary>
        /// El login con una contrasena incorrecta devuelve false.
        /// </summary>
        [TestMethod]
        public void LoginConContrasenaIncorrectaDebeDevolverFalse()
        {
            // Arrange
            var nombreUsuario = "mar2";
            var contrasena = "otra";

            // Act
            var resultado = loginController.Login(nombreUsuario, contrasena);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// El login con una contrasena incorrecta no guarda a nadie como persona actual.
        /// </summary>
        [TestMethod]
        public void LoginConContrasenaIncorrectaNoDebeGuardarLaPersonaActual()
        {
            // Arrange
            var nombreUsuario = "mar2";
            var contrasena = "otra";

            // Act
            loginController.Login(nombreUsuario, contrasena);

            // Assert
            Assert.IsNull(servicioDePrueba.Servicio.PersonaActual);
        }

        /// <summary>
        /// Un usuario desactivado no puede entrar, aunque los datos sean correctos.
        /// </summary>
        [TestMethod]
        public void LoginConUsuarioDesactivadoDebeDevolverFalse()
        {
            // Arrange
            var nombreUsuario = "car3";
            var contrasena = "car3123";

            // Act
            var resultado = loginController.Login(nombreUsuario, contrasena);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// El login con los campos vacios devuelve false.
        /// </summary>
        [TestMethod]
        public void LoginConCamposVaciosDebeDevolverFalse()
        {
            // Arrange
            var nombreUsuario = string.Empty;
            var contrasena = string.Empty;

            // Act
            var resultado = loginController.Login(nombreUsuario, contrasena);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// El login de un administrador guarda al administrador como persona actual.
        /// </summary>
        [TestMethod]
        public void LoginConAdministradorDebeGuardarElAdministradorActual()
        {
            // Arrange
            var nombreUsuario = "admin0";
            var contrasena = "admin0123";

            // Act
            loginController.Login(nombreUsuario, contrasena);

            // Assert
            Assert.IsNotNull(servicioDePrueba.Servicio.AdministradorActual);
        }
    }
}