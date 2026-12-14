using FitCR.Controlador.Abstracciones;
using FitCR.Modelo;
using Moq;

namespace FitCR.Controlador.Tests
{
    /// <summary>
    /// Arma un InformationService con lectores simulados y listas vacias, para usar en las pruebas.
    /// </summary>
    public class ServicioDePrueba
    {
        /// <summary>
        /// Crea el servicio. Todos los lectores devuelven listas vacias y guardan con exito.
        /// </summary>
        public ServicioDePrueba()
        {
            UsuarioHandler = CrearHandler<Usuario>();
            PagoHandler = CrearHandler<Pago>();

            Servicio = new InformationService(
                UsuarioHandler.Object,
                CrearHandler<Entrenador>().Object,
                CrearHandler<Rutina>().Object,
                CrearHandler<Visita>().Object,
                CrearHandler<Medicion>().Object,
                CrearHandler<Clase>().Object,
                CrearHandler<Meta>().Object,
                CrearHandler<AumentoPeso>().Object,
                CrearHandler<Administrador>().Object,
                PagoHandler.Object);
        }

        /// <summary>
        /// El servicio que usan los controladores en las pruebas.
        /// </summary>
        public InformationService Servicio { get; }

        /// <summary>
        /// Lector simulado de usuarios, para poder cambiar lo que devuelve o revisar cuando se llama.
        /// </summary>
        public Mock<IDataHandler<Usuario>> UsuarioHandler { get; }

        /// <summary>
        /// Lector simulado de pagos, para poder cambiar lo que devuelve o revisar cuando se llama.
        /// </summary>
        public Mock<IDataHandler<Pago>> PagoHandler { get; }

        // Crea un lector simulado que devuelve una lista vacia al cargar y true al guardar.
        private static Mock<IDataHandler<T>> CrearHandler<T>()
        {
            var handler = new Mock<IDataHandler<T>>();
            handler.Setup(h => h.LoadData(It.IsAny<string>())).Returns(new List<T>());
            handler.Setup(h => h.SaveData(It.IsAny<string>(), It.IsAny<List<T>>())).Returns(true);
            return handler;
        }
    }
}