using System.Globalization;
using FitCR.Modelo;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Pruebas de <see cref="PagosController"/>.
    /// </summary>
    [TestClass]
    public class PagosControllerTest
    {
        private ServicioDePrueba servicioDePrueba = null!;
        private PagosController pagosController = null!;

        // Maria es el primer usuario de la lista.
        private Usuario Maria => servicioDePrueba.Servicio.Usuarios[0];

        /// <summary>
        /// Se ejecuta antes de cada prueba y deja a Maria y a Carlos, sin pagos.
        /// </summary>
        [TestInitialize]
        public void Preparar()
        {
            servicioDePrueba = new ServicioDePrueba();
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("2", "Maria", "mar2", "mar2123", "54", "60", "1.63", "{5;6}", "true"));
            servicioDePrueba.Servicio.Usuarios.Add(new Usuario("3", "Carlos", "car3", "car3123", "20", "77.3", "1.6", "{}", "true"));

            pagosController = new PagosController(servicioDePrueba.Servicio);
        }

        // Crea un pago con las fechas indicadas.
        private static Pago CrearPago(string id, string idUsuario, DateTime fechaPago, DateTime fechaVencimiento)
        {
            return new Pago(
                id,
                idUsuario,
                "25000",
                fechaPago.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                fechaVencimiento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Buscar un pago que existe devuelve ese pago.
        /// </summary>
        [TestMethod]
        public void BuscarPagoConIdExistenteDebeDevolverElPago()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("7", "2", DateTime.Today, DateTime.Today.AddMonths(1)));

            // Act
            var pago = pagosController.BuscarPago("7");

            // Assert
            Assert.IsNotNull(pago);
            Assert.AreEqual("7", pago.Id);
        }

        /// <summary>
        /// Buscar un pago que no existe devuelve null.
        /// </summary>
        [TestMethod]
        public void BuscarPagoConIdInexistenteDebeDevolverNull()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("7", "2", DateTime.Today, DateTime.Today.AddMonths(1)));

            // Act
            var pago = pagosController.BuscarPago("99");

            // Assert
            Assert.IsNull(pago);
        }

        /// <summary>
        /// Buscar el nombre de un usuario que existe devuelve su nombre.
        /// </summary>
        [TestMethod]
        public void BuscarNombreUsuarioConIdExistenteDebeDevolverElNombre()
        {
            // Arrange
            var idUsuario = "2";

            // Act
            var nombre = pagosController.BuscarNombreUsuario(idUsuario);

            // Assert
            Assert.AreEqual("Maria", nombre);
        }

        /// <summary>
        /// Buscar el nombre de un usuario que no existe devuelve un texto generico.
        /// </summary>
        [TestMethod]
        public void BuscarNombreUsuarioConIdInexistenteDebeDevolverUnUsuario()
        {
            // Arrange
            var idUsuario = "99";

            // Act
            var nombre = pagosController.BuscarNombreUsuario(idUsuario);

            // Assert
            Assert.AreEqual("un usuario", nombre);
        }

        /// <summary>
        /// El ultimo pago es el que vence mas adelante.
        /// </summary>
        [TestMethod]
        public void BuscarUltimoPagoDebeDevolverElQueVenceMasAdelante()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "2", DateTime.Today.AddDays(-60), DateTime.Today.AddDays(-30)));
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("1", "2", DateTime.Today.AddDays(-30), DateTime.Today));

            // Act
            var ultimo = pagosController.BuscarUltimoPago("2");

            // Assert
            Assert.IsNotNull(ultimo);
            Assert.AreEqual("1", ultimo.Id);
        }

        /// <summary>
        /// Si el usuario nunca ha pagado, no hay ultimo pago.
        /// </summary>
        [TestMethod]
        public void BuscarUltimoPagoSinPagosDebeDevolverNull()
        {
            // Arrange
            var idUsuario = "2";

            // Act
            var ultimo = pagosController.BuscarUltimoPago(idUsuario);

            // Assert
            Assert.IsNull(ultimo);
        }

        /// <summary>
        /// El ultimo pago de un usuario no toma en cuenta los pagos de otros usuarios.
        /// </summary>
        [TestMethod]
        public void BuscarUltimoPagoNoDebeUsarPagosDeOtrosUsuarios()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "3", DateTime.Today, DateTime.Today.AddMonths(1)));

            // Act
            var ultimo = pagosController.BuscarUltimoPago("2");

            // Assert
            Assert.IsNull(ultimo);
        }

        /// <summary>
        /// Los pagos del usuario salen del mas reciente al mas antiguo.
        /// </summary>
        [TestMethod]
        public void ObtenerPagosDeUsuarioDebeDevolverDelMasRecienteAlMasAntiguo()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "2", DateTime.Today.AddDays(-60), DateTime.Today.AddDays(-30)));
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("1", "2", DateTime.Today.AddDays(-30), DateTime.Today));

            // Act
            var pagos = pagosController.ObtenerPagosDeUsuario("2");

            // Assert
            Assert.AreEqual("1", pagos[0].Id);
            Assert.AreEqual("0", pagos[1].Id);
        }

        /// <summary>
        /// Los pagos del usuario no incluyen los de otros usuarios.
        /// </summary>
        [TestMethod]
        public void ObtenerPagosDeUsuarioDebeDevolverSoloLosDelUsuario()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "2", DateTime.Today.AddDays(-30), DateTime.Today));
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("1", "3", DateTime.Today, DateTime.Today.AddMonths(1)));

            // Act
            var pagos = pagosController.ObtenerPagosDeUsuario("2");

            // Assert
            Assert.AreEqual(1, pagos.Count);
        }

        /// <summary>
        /// Un usuario que nunca ha pagado se puede cobrar.
        /// </summary>
        [TestMethod]
        public void PuedeCobrarseSinPagosDebeDevolverTrue()
        {
            // Arrange
            var usuario = Maria;

            // Act
            var resultado = pagosController.PuedeCobrarse(usuario);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Un usuario con la mensualidad vencida se puede cobrar.
        /// </summary>
        [TestMethod]
        public void PuedeCobrarseConMensualidadVencidaDebeDevolverTrue()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "2", DateTime.Today.AddDays(-40), DateTime.Today.AddDays(-1)));

            // Act
            var resultado = pagosController.PuedeCobrarse(Maria);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Un usuario al que le faltan exactamente los dias de aviso se puede cobrar.
        /// </summary>
        [TestMethod]
        public void PuedeCobrarseFaltandoLosDiasDeAvisoDebeDevolverTrue()
        {
            // Arrange
            var vencimiento = DateTime.Today.AddDays(PagosController.DiasDeAviso);
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "2", DateTime.Today.AddDays(-25), vencimiento));

            // Act
            var resultado = pagosController.PuedeCobrarse(Maria);

            // Assert
            Assert.IsTrue(resultado);
        }

        /// <summary>
        /// Un usuario al que le falta un dia mas que los dias de aviso no se puede cobrar.
        /// </summary>
        [TestMethod]
        public void PuedeCobrarseFaltandoMasQueLosDiasDeAvisoDebeDevolverFalse()
        {
            // Arrange
            var vencimiento = DateTime.Today.AddDays(PagosController.DiasDeAviso + 1);
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "2", DateTime.Today.AddDays(-24), vencimiento));

            // Act
            var resultado = pagosController.PuedeCobrarse(Maria);

            // Assert
            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Cobrar sin usuario devuelve null.
        /// </summary>
        [TestMethod]
        public void CobrarConUsuarioNullDebeDevolverNull()
        {
            // Arrange
            Usuario? usuario = null;

            // Act
            var pago = pagosController.Cobrar(usuario);

            // Assert
            Assert.IsNull(pago);
        }

        /// <summary>
        /// El cobro de un usuario que nunca ha pagado vence en un mes a partir de hoy.
        /// </summary>
        [TestMethod]
        public void CobrarSinPagosDebeVencerEnUnMesADesdeHoy()
        {
            // Arrange
            var usuario = Maria;

            // Act
            var pago = pagosController.Cobrar(usuario);

            // Assert
            Assert.IsNotNull(pago);
            Assert.AreEqual(DateTime.Today, pago.FechaPago);
            Assert.AreEqual(DateTime.Today.AddMonths(1), pago.FechaVencimiento);
        }

        /// <summary>
        /// El cobro usa el monto de la mensualidad y el usuario correcto.
        /// </summary>
        [TestMethod]
        public void CobrarDebeUsarElMontoDeLaMensualidadYElUsuario()
        {
            // Arrange
            var usuario = Maria;

            // Act
            var pago = pagosController.Cobrar(usuario);

            // Assert
            Assert.IsNotNull(pago);
            Assert.AreEqual(PagosController.MontoMensualidad, pago.Monto);
            Assert.AreEqual("2", pago.IdUsuario);
        }

        /// <summary>
        /// Si la mensualidad ya vencio, la nueva empieza hoy.
        /// </summary>
        [TestMethod]
        public void CobrarConMensualidadVencidaDebeEmpezarHoy()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "2", DateTime.Today.AddDays(-40), DateTime.Today.AddDays(-10)));

            // Act
            var pago = pagosController.Cobrar(Maria);

            // Assert
            Assert.IsNotNull(pago);
            Assert.AreEqual(DateTime.Today.AddMonths(1), pago.FechaVencimiento);
        }

        /// <summary>
        /// Si la mensualidad esta por vencer, la nueva empieza cuando vence la anterior.
        /// </summary>
        [TestMethod]
        public void CobrarConMensualidadPorVencerDebeEmpezarCuandoVenceLaAnterior()
        {
            // Arrange
            var vencimientoAnterior = DateTime.Today.AddDays(3);
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "2", DateTime.Today.AddDays(-27), vencimientoAnterior));

            // Act
            var pago = pagosController.Cobrar(Maria);

            // Assert
            Assert.IsNotNull(pago);
            Assert.AreEqual(vencimientoAnterior.AddMonths(1), pago.FechaVencimiento);
        }

        /// <summary>
        /// Si la mensualidad esta al dia, no se cobra y devuelve null.
        /// </summary>
        [TestMethod]
        public void CobrarConMensualidadAlDiaDebeDevolverNull()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "2", DateTime.Today.AddDays(-5), DateTime.Today.AddDays(25)));

            // Act
            var pago = pagosController.Cobrar(Maria);

            // Assert
            Assert.IsNull(pago);
        }

        /// <summary>
        /// El nuevo pago recibe el siguiente id al mayor que ya existe.
        /// </summary>
        [TestMethod]
        public void CobrarDebeAsignarElSiguienteIdAlMayor()
        {
            // Arrange
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("0", "3", DateTime.Today, DateTime.Today.AddMonths(1)));
            servicioDePrueba.Servicio.Pagos.Add(CrearPago("5", "3", DateTime.Today, DateTime.Today.AddMonths(1)));

            // Act
            var pago = pagosController.Cobrar(Maria);

            // Assert
            Assert.IsNotNull(pago);
            Assert.AreEqual("6", pago.Id);
        }

        /// <summary>
        /// El cobro agrega el pago a la lista de pagos.
        /// </summary>
        [TestMethod]
        public void CobrarDebeAgregarElPagoALaLista()
        {
            // Arrange
            var usuario = Maria;

            // Act
            pagosController.Cobrar(usuario);

            // Assert
            Assert.AreEqual(1, servicioDePrueba.Servicio.Pagos.Count);
        }

        /// <summary>
        /// El cobro guarda los pagos una sola vez.
        /// </summary>
        [TestMethod]
        public void CobrarDebeGuardarLosPagosUnaVez()
        {
            // Arrange
            var usuario = Maria;

            // Act
            pagosController.Cobrar(usuario);

            // Assert
            servicioDePrueba.PagoHandler.Verify(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Pago>>()), Times.Once);
        }

        /// <summary>
        /// Si no se pueden guardar los pagos, el cobro devuelve null.
        /// </summary>
        [TestMethod]
        public void CobrarSiNoSeGuardaDebeDevolverNull()
        {
            // Arrange
            servicioDePrueba.PagoHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Pago>>())).Returns(false);

            // Act
            var pago = pagosController.Cobrar(Maria);

            // Assert
            Assert.IsNull(pago);
        }

        /// <summary>
        /// Si no se pueden guardar los pagos, el pago no queda en la lista.
        /// </summary>
        [TestMethod]
        public void CobrarSiNoSeGuardaNoDebeDejarElPagoEnLaLista()
        {
            // Arrange
            servicioDePrueba.PagoHandler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<Pago>>())).Returns(false);

            // Act
            pagosController.Cobrar(Maria);

            // Assert
            Assert.AreEqual(0, servicioDePrueba.Servicio.Pagos.Count);
        }
    }
}