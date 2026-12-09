using FitCR.Controlador.Abstracciones;
using FitCR.Modelo;

namespace FitCR.Controlador
{
    /// <summary>
    /// Carga la informacion del sistema y la guarda para usarla en las pantallas.
    /// </summary>
    public class InformationService
    {
        /// <summary>
        /// Crea el servicio y carga todos los datos desde sus archivos.
        /// </summary>
        /// <param name="usuarioDataHandler">Lector de datos de usuarios.</param>
        /// <param name="entrenadorDataHandler">Lector de datos de entrenadores.</param>
        /// <param name="rutinaDataHandler">Lector de datos de rutinas.</param>
        /// <param name="visitaDataHandler">Lector de datos de visitas.</param>
        /// <param name="medicionDataHandler">Lector de datos de mediciones.</param>
        /// <param name="claseDataHandler">Lector de datos de clases.</param>
        /// <param name="metaDataHandler">Lector de datos de metas.</param>
        /// <param name="aumentoDataHandler">Lector de datos de aumentos de peso.</param>
        /// <param name="administradorDataHandler">Lector de datos de administradores.</param>
        /// <param name="pagoDataHandler">Lector de datos de pagos.</param>
        public InformationService(
            IDataHandler<Usuario> usuarioDataHandler,
            IDataHandler<Entrenador> entrenadorDataHandler,
            IDataHandler<Rutina> rutinaDataHandler,
            IDataHandler<Visita> visitaDataHandler,
            IDataHandler<Medicion> medicionDataHandler,
            IDataHandler<Clase> claseDataHandler,
            IDataHandler<Meta> metaDataHandler,
            IDataHandler<AumentoPeso> aumentoDataHandler,
            IDataHandler<Administrador> administradorDataHandler,
            IDataHandler<Pago> pagoDataHandler)
        {
            UsuarioDataHandler = usuarioDataHandler;
            EntrenadorDataHandler = entrenadorDataHandler;
            RutinaDataHandler = rutinaDataHandler;
            VisitaDataHandler = visitaDataHandler;
            MedicionDataHandler = medicionDataHandler;
            ClaseDataHandler = claseDataHandler;
            MetaDataHandler = metaDataHandler;
            AumentoDataHandler = aumentoDataHandler;
            AdministradorDataHandler = administradorDataHandler;
            PagoDataHandler = pagoDataHandler;

            Usuarios = UsuarioDataHandler.LoadData(Configuracion.RutaUsuarios);
            Entrenadores = EntrenadorDataHandler.LoadData(Configuracion.RutaEntrenadores);
            Rutinas = RutinaDataHandler.LoadData(Configuracion.RutaRutinas);
            Visitas = VisitaDataHandler.LoadData(Configuracion.RutaVisitas);
            Mediciones = MedicionDataHandler.LoadData(Configuracion.RutaMediciones);
            Clases = ClaseDataHandler.LoadData(Configuracion.RutaClases);
            Metas = MetaDataHandler.LoadData(Configuracion.RutaMetas);
            Aumentos = AumentoDataHandler.LoadData(Configuracion.RutaAumentos);
            Administradores = AdministradorDataHandler.LoadData(Configuracion.RutaAdministradores);
            Pagos = PagoDataHandler.LoadData(Configuracion.RutaPagos);
        }

        /// <summary>
        /// Lector y guardador de datos de usuarios.
        /// </summary>
        public IDataHandler<Usuario> UsuarioDataHandler { get; set; }

        /// <summary>
        /// Lector y guardador de datos de entrenadores.
        /// </summary>
        public IDataHandler<Entrenador> EntrenadorDataHandler { get; set; }

        /// <summary>
        /// Lector y guardador de datos de rutinas.
        /// </summary>
        public IDataHandler<Rutina> RutinaDataHandler { get; set; }

        /// <summary>
        /// Lector y guardador de datos de visitas.
        /// </summary>
        public IDataHandler<Visita> VisitaDataHandler { get; set; }

        /// <summary>
        /// Lector y guardador de datos de mediciones.
        /// </summary>
        public IDataHandler<Medicion> MedicionDataHandler { get; set; }

        /// <summary>
        /// Lector y guardador de datos de clases.
        /// </summary>
        public IDataHandler<Clase> ClaseDataHandler { get; set; }

        /// <summary>
        /// Lector y guardador de datos de metas.
        /// </summary>
        public IDataHandler<Meta> MetaDataHandler { get; set; }

        /// <summary>
        /// Lector y guardador de datos de aumentos de peso.
        /// </summary>
        public IDataHandler<AumentoPeso> AumentoDataHandler { get; set; }

        /// <summary>
        /// Lector y guardador de datos de administradores.
        /// </summary>
        public IDataHandler<Administrador> AdministradorDataHandler { get; set; }

        /// <summary>
        /// Lector y guardador de datos de pagos.
        /// </summary>
        public IDataHandler<Pago> PagoDataHandler { get; set; }

        /// <summary>
        /// Usuarios cargados del archivo.
        /// </summary>
        public List<Usuario> Usuarios { get; set; }

        /// <summary>
        /// Entrenadores cargados del archivo.
        /// </summary>
        public List<Entrenador> Entrenadores { get; set; }

        /// <summary>
        /// Rutinas cargadas del archivo.
        /// </summary>
        public List<Rutina> Rutinas { get; set; }

        /// <summary>
        /// Visitas al gimnasio cargadas del archivo.
        /// </summary>
        public List<Visita> Visitas { get; set; }

        /// <summary>
        /// Mediciones cargadas del archivo.
        /// </summary>
        public List<Medicion> Mediciones { get; set; }

        /// <summary>
        /// Clases del gimnasio cargadas del archivo.
        /// </summary>
        public List<Clase> Clases { get; set; }

        /// <summary>
        /// Metas de los usuarios cargadas del archivo.
        /// </summary>
        public List<Meta> Metas { get; set; }

        /// <summary>
        /// Pesos levantados en los ejercicios, cargados del archivo.
        /// </summary>
        public List<AumentoPeso> Aumentos { get; set; }

        /// <summary>
        /// Administradores cargados del archivo.
        /// </summary>
        public List<Administrador> Administradores { get; set; }

        /// <summary>
        /// Pagos de mensualidades cargados del archivo.
        /// </summary>
        public List<Pago> Pagos { get; set; }

        /// <summary>
        /// Persona que inicio sesion. Si no hay nadie, es null.
        /// </summary>
        public Persona? PersonaActual { get; set; }

        /// <summary>
        /// La persona actual como usuario. Es null si quien entro no es un usuario.
        /// </summary>
        public Usuario? UsuarioActual => PersonaActual as Usuario;

        /// <summary>
        /// La persona actual como entrenador. Es null si quien entro no es un entrenador.
        /// </summary>
        public Entrenador? EntrenadorActual => PersonaActual as Entrenador;

        /// <summary>
        /// La persona actual como administrador. Es null si quien entro no es un administrador.
        /// </summary>
        public Administrador? AdministradorActual => PersonaActual as Administrador;
    }
}