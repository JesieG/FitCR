using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="RegistroController"/>.
    /// </summary>
    [TestClass]
    public class RegistroControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private RegistroController registroController = null!;

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja el servicio sin usuarios.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            registroController = new RegistroController(servicioDePrueba.Servicio);
        }

        /// <summary>
        /// Registrar con datos validos devuelve true.
        /// </summary>
        [TestMethod]
        public void RegistrarConDatosValidosDebeDevolverTrue()
        {
            // Arrange
            // Los datos validos se escriben directo en la llamada.

            // Act
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60.5", "165");

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Registrar agrega el usuario a la lista.
        /// </summary>
        [TestMethod]
        public void RegistrarConDatosValidosDebeAgregarElUsuario()
        {
            // Act
            registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60.5", "165");

            // Assert
            Assert.AreEqual(1, servicioDePrueba.Servicio.Usuarios.Count);
            Assert.AreEqual("Laura Mora", servicioDePrueba.Servicio.Usuarios[0].Nombre);
        }

        /// <summary>
        /// El id del usuario nuevo es la cantidad de usuarios que ya habia.
        /// </summary>
        [TestMethod]
        public void RegistrarDebeAsignarElIdSegunLaCantidadDeUsuarios()
        {
            // Act
            registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60.5", "165");

            // Assert
            Assert.AreEqual("0", servicioDePrueba.Servicio.Usuarios[0].Id);
        }

        /// <summary>
        /// El usuario recien registrado queda activo y sin rutinas.
        /// </summary>
        [TestMethod]
        public void RegistrarDebeDejarAlUsuarioActivoYSinRutinas()
        {
            // Act
            registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60.5", "165");

            // Assert
            var usuario = servicioDePrueba.Servicio.Usuarios[0];
            Assert.IsTrue(usuario.Activo);
            Assert.AreEqual(0, usuario.Rutinas.Count);
        }

        /// <summary>
        /// La estatura se recibe en centimetros y se guarda en metros.
        /// </summary>
        [TestMethod]
        public void RegistrarDebeGuardarLaEstaturaEnMetros()
        {
            // Act
            registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60.5", "165");

            // Assert
            Assert.AreEqual(1.65, servicioDePrueba.Servicio.Usuarios[0].Estatura, 0.0001);
        }

        /// <summary>
        /// El peso se acepta con coma como separador decimal.
        /// </summary>
        [TestMethod]
        public void RegistrarConPesoConComaDecimalDebeAceptarlo()
        {
            // Act
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60,5", "165");

            // Assert
            Assert.IsTrue(resultado);
            Assert.AreEqual(60.5, servicioDePrueba.Servicio.Usuarios[0].Peso, 0.0001);
        }

        /// <summary>
        /// Registrar guarda los usuarios una sola vez.
        /// </summary>
        [TestMethod]
        public void RegistrarDebeGuardarLosUsuariosUnaVez()
        {
            // Act
            registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60.5", "165");

            // Assert
            servicioDePrueba.UsuarioHandler.Verify(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Usuario>>()), Times.Once);
        }

        /// <summary>
        /// Registrar con el nombre vacio devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConNombreVacioDebeDevolverFalse()
        {
            // Act
            var resultado = registroController.Registrar(" ", "lau6", "lau6123", "25", "60.5", "165");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una coma en el nombre devuelve false, porque la coma separa las columnas del CSV.
        /// </summary>
        [TestMethod]
        public void RegistrarConComaEnElNombreDebeDevolverFalse()
        {
            // Act
            var resultado = registroController.Registrar("Mora, Laura", "lau6", "lau6123", "25", "60.5", "165");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una coma en la contrasena devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConComaEnLaContrasenaDebeDevolverFalse()
        {
            // Act
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau,6123", "25", "60.5", "165");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una edad que no es numero devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConEdadNoNumericaDebeDevolverFalse()
        {
            // Act
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau6123", "abc", "60.5", "165");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una edad fuera del rango permitido devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConEdadFueraDeRangoDebeDevolverFalse()
        {
            // Act
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau6123", "9", "60.5", "165");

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
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "abc", "165");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con un peso fuera del rango permitido devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConPesoFueraDeRangoDebeDevolverFalse()
        {
            // Act
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "301", "165");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una estatura que no es numero devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConEstaturaNoNumericaDebeDevolverFalse()
        {
            // Act
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60.5", "abc");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con una estatura fuera del rango permitido devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConEstaturaFueraDeRangoDebeDevolverFalse()
        {
            // Act
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60.5", "251");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Registrar con un nombre de usuario que ya existe devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarConNombreDeUsuarioRepetidoDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("0", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{}", "true"));

            // Act
            var resultado = registroController.Registrar("Otra Maria", "mar2", "clave123", "25", "60.5", "165");

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Un registro con datos invalidos no agrega ningun usuario.
        /// </summary>
        [TestMethod]
        public void RegistrarConDatosInvalidosNoDebeAgregarUsuarios()
        {
            // Act
            registroController.Registrar("Laura Mora", "lau6", "lau6123", "9", "60.5", "165");

            // Assert
            Assert.AreEqual(0, servicioDePrueba.Servicio.Usuarios.Count);
        }

        /// <summary>
        /// Si no se pueden guardar los usuarios, registrar devuelve false.
        /// </summary>
        [TestMethod]
        public void RegistrarSiNoSeGuardaDebeDevolverFalse()
        {
            // Arrange
            servicioDePrueba.UsuarioHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Usuario>>())).Returns(false);

            // Act
            var resultado = registroController.Registrar("Laura Mora", "lau6", "lau6123", "25", "60.5", "165");

            // Assert
            Assert.IsFalse(resultado);
        }
    }
}