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
            EntrenadorHandler = CrearHandler<Entrenador>();
            RutinaHandler = CrearHandler<Rutina>();
            VisitaHandler = CrearHandler<Visita>();
            MedicionHandler = CrearHandler<Medicion>();
            ClaseHandler = CrearHandler<Clase>();
            MetaHandler = CrearHandler<Meta>();
            AumentoHandler = CrearHandler<AumentoPeso>();
            AdministradorHandler = CrearHandler<Administrador>();
            PagoHandler = CrearHandler<Pago>();

            Servicio = new InformationService(
                UsuarioHandler.Object,
                EntrenadorHandler.Object,
                RutinaHandler.Object,
                VisitaHandler.Object,
                MedicionHandler.Object,
                ClaseHandler.Object,
                MetaHandler.Object,
                AumentoHandler.Object,
                AdministradorHandler.Object,
                PagoHandler.Object);
        }

        /// <summary>
        /// El servicio que usan los controladores en las pruebas.
        /// </summary>
        public InformationService Servicio { get; }

        /// <summary>
        /// Lector simulado de usuarios.
        /// </summary>
        public Mock<IDataHandler<Usuario>> UsuarioHandler { get; }

        /// <summary>
        /// Lector simulado de entrenadores.
        /// </summary>
        public Mock<IDataHandler<Entrenador>> EntrenadorHandler { get; }

        /// <summary>
        /// Lector simulado de rutinas.
        /// </summary>
        public Mock<IDataHandler<Rutina>> RutinaHandler { get; }

        /// <summary>
        /// Lector simulado de visitas.
        /// </summary>
        public Mock<IDataHandler<Visita>> VisitaHandler { get; }

        /// <summary>
        /// Lector simulado de mediciones.
        /// </summary>
        public Mock<IDataHandler<Medicion>> MedicionHandler { get; }

        /// <summary>
        /// Lector simulado de clases.
        /// </summary>
        public Mock<IDataHandler<Clase>> ClaseHandler { get; }

        /// <summary>
        /// Lector simulado de metas.
        /// </summary>
        public Mock<IDataHandler<Meta>> MetaHandler { get; }

        /// <summary>
        /// Lector simulado de aumentos de peso.
        /// </summary>
        public Mock<IDataHandler<AumentoPeso>> AumentoHandler { get; }

        /// <summary>
        /// Lector simulado de administradores.
        /// </summary>
        public Mock<IDataHandler<Administrador>> AdministradorHandler { get; }

        /// <summary>
        /// Lector simulado de pagos.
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