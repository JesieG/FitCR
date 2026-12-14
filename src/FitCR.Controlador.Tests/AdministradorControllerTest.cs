using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="AdministradorController"/>.
    /// </summary>
    [TestClass]
    public class AdministradorControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private AdministradorController administradorController = null!;

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja un usuario activo llamado Maria.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{5;6}", "true"));

            administradorController = new AdministradorController(servicioDePrueba.Servicio);
        }

        /// <summary>
        /// Resetear la contrasena con datos validos devuelve true.
        /// </summary>
        [TestMethod]
        public void ResetearContrasenaConDatosValidosDebeDevolverTrue()
        {
            // Arrange
            var idUsuario = "2";
            var nuevaContrasena = "nueva123";

            // Act
            var resultado = administradorController.ResetearContrasena(idUsuario, nuevaContrasena);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Resetear la contrasena cambia la contrasena del usuario.
        /// </summary>
        [TestMethod]
        public void ResetearContrasenaDebeCambiarLaContrasenaDelUsuario()
        {
            // Arrange
            var idUsuario = "2";
            var nuevaContrasena = "nueva123";

            // Act
            administradorController.ResetearContrasena(idUsuario, nuevaContrasena);

            // Assert
            Assert.AreEqual("nueva123", servicioDePrueba.Servicio.Usuarios[0].Contrasena);
        }

        /// <summary>
        /// Resetear la contrasena quita los espacios del inicio y del final.
        /// </summary>
        [TestMethod]
        public void ResetearContrasenaDebeQuitarLosEspaciosDelInicioYDelFinal()
        {
            // Arrange
            var idUsuario = "2";
            var nuevaContrasena = "  nueva123  ";

            // Act
            administradorController.ResetearContrasena(idUsuario, nuevaContrasena);

            // Assert
            Assert.AreEqual("nueva123", servicioDePrueba.Servicio.Usuarios[0].Contrasena);
        }

        /// <summary>
        /// Resetear la contrasena guarda los usuarios una sola vez.
        /// </summary>
        [TestMethod]
        public void ResetearContrasenaDebeGuardarLosUsuariosUnaVez()
        {
            // Arrange
            var idUsuario = "2";
            var nuevaContrasena = "nueva123";

            // Act
            administradorController.ResetearContrasena(idUsuario, nuevaContrasena);

            // Assert
            servicioDePrueba.UsuarioHandler.Verify(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Usuario>>()), Times.Once);
        }

        /// <summary>
        /// Resetear con una contrasena vacia devuelve false.
        /// </summary>
        [TestMethod]
        public void ResetearContrasenaConContrasenaVaciaDebeDevolverFalse()
        {
            // Arrange
            var idUsuario = "2";
            var nuevaContrasena = " ";

            // Act
            var resultado = administradorController.ResetearContrasena(idUsuario, nuevaContrasena);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Resetear con una contrasena que tiene coma devuelve false, porque la coma separa las columnas del CSV.
        /// </summary>
        [TestMethod]
        public void ResetearContrasenaConComaDebeDevolverFalse()
        {
            // Arrange
            var idUsuario = "2";
            var nuevaContrasena = "a,b";

            // Act
            var resultado = administradorController.ResetearContrasena(idUsuario, nuevaContrasena);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Resetear la contrasena de un usuario que no existe devuelve false.
        /// </summary>
        [TestMethod]
        public void ResetearContrasenaConUsuarioInexistenteDebeDevolverFalse()
        {
            // Arrange
            var idUsuario = "99";
            var nuevaContrasena = "nueva123";

            // Act
            var resultado = administradorController.ResetearContrasena(idUsuario, nuevaContrasena);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Si no se pueden guardar los datos, la contrasena vuelve a ser la anterior.
        /// </summary>
        [TestMethod]
        public void ResetearContrasenaSiNoSeGuardaDebeDejarLaContrasenaAnterior()
        {
            // Arrange
            servicioDePrueba.UsuarioHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Usuario>>())).Returns(false);

            // Act
            var resultado = administradorController.ResetearContrasena("2", "nueva123");

            // Assert
            Assert.IsFalse(resultado);
            Assert.AreEqual("mar2123", servicioDePrueba.Servicio.Usuarios[0].Contrasena);
        }

        /// <summary>
        /// Desactivar a un usuario activo lo deja desactivado.
        /// </summary>
        [TestMethod]
        public void CambiarEstadoDeUsuarioConFalseDebeDesactivarlo()
        {
            // Arrange
            var idUsuario = "2";

            // Act
            var resultado = administradorController.CambiarEstadoDeUsuario(idUsuario, false);

            // Assert
            Assert.IsTrue(resultado);
            Assert.IsFalse(servicioDePrueba.Servicio.Usuarios[0].Activo);
        }

        /// <summary>
        /// Activar a un usuario desactivado lo deja activo.
        /// </summary>
        [TestMethod]
        public void CambiarEstadoDeUsuarioConTrueDebeActivarlo()
        {
            // Arrange
            var idUsuario = "2";
            servicioDePrueba.Servicio.Usuarios[0].Activo = false;

            // Act
            var resultado = administradorController.CambiarEstadoDeUsuario(idUsuario, true);

            // Assert
            Assert.IsTrue(resultado);
            Assert.IsTrue(servicioDePrueba.Servicio.Usuarios[0].Activo);
        }

        /// <summary>
        /// Cambiar el estado de un usuario que no existe devuelve false.
        /// </summary>
        [TestMethod]
        public void CambiarEstadoDeUsuarioConUsuarioInexistenteDebeDevolverFalse()
        {
            // Arrange
            var idUsuario = "99";

            // Act
            var resultado = administradorController.CambiarEstadoDeUsuario(idUsuario, false);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Si no se pueden guardar los datos, el usuario vuelve a su estado anterior.
        /// </summary>
        [TestMethod]
        public void CambiarEstadoDeUsuarioSiNoSeGuardaDebeDejarElEstadoAnterior()
        {
            // Arrange
            servicioDePrueba.UsuarioHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Usuario>>())).Returns(false);

            // Act
            var resultado = administradorController.CambiarEstadoDeUsuario("2", false);

            // Assert
            Assert.IsFalse(resultado);
            Assert.IsTrue(servicioDePrueba.Servicio.Usuarios[0].Activo);
        }
    }
}