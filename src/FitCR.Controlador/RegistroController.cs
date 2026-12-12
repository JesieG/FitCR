using System.Globalization;
using FitCR.Modelo;

namespace FitCR.Controlador
{
    /// <summary>
    /// Registra usuarios nuevos en el sistema.
    /// </summary>
    public class RegistroController
    {
        // Rangos validos para los datos del registro.
        private const double EdadMinima = 10;
        private const double EdadMaxima = 100;
        private const double PesoMinimo = 20;
        private const double PesoMaximo = 300;
        private const double EstaturaMinimaCm = 50;
        private const double EstaturaMaximaCm = 250;
        private const double CentimetrosPorMetro = 100;

        /// <summary>
        /// Crea el controlador con el servicio que tiene los datos.
        /// </summary>
        public RegistroController(InformationService informationService)
        {
            InformationService = informationService;
        }

        /// <summary>
        /// Servicio con la informacion del sistema.
        /// </summary>
        public InformationService InformationService { get; set; }

        /// <summary>
        /// Valida los datos, crea el usuario y lo guarda en el archivo. La estatura se recibe en centimetros.
        /// </summary>
        /// <returns>True si se registro, false si algun dato no es valido.</returns>
        public bool Registrar(string nombre, string usuario, string contrasena, string edad, string peso, string estaturaCm)
        {
            if (!TextosValidos(nombre, usuario, contrasena))
            {
                return false;
            }

            if (!int.TryParse(edad, out int edadNumero) || !EstaEnRango(edadNumero, EdadMinima, EdadMaxima))
            {
                return false;
            }

            if (!LeerEnRango(peso, PesoMinimo, PesoMaximo, out double pesoNumero))
            {
                return false;
            }

            if (!LeerEnRango(estaturaCm, EstaturaMinimaCm, EstaturaMaximaCm, out double estaturaEnCm))
            {
                return false;
            }

            // El nombre de usuario no puede repetirse, ni entre usuarios ni entre entrenadores.
            if (ExisteNombreDeUsuario(usuario))
            {
                return false;
            }

            // La estatura se escribe en centimetros pero se guarda en metros, que es lo que usa el calculo del IMC.
            var estaturaMetros = Math.Round(estaturaEnCm / CentimetrosPorMetro, 4);

            // El nuevo id es la cantidad de usuarios que ya hay. Empieza sin rutinas.
            var nuevoId = InformationService.Usuarios.Count.ToString();
            var nuevo = new Usuario(
                nuevoId,
                nombre,
                usuario,
                contrasena,
                edadNumero.ToString(),
                pesoNumero.ToString(CultureInfo.InvariantCulture),
                estaturaMetros.ToString(CultureInfo.InvariantCulture),
                "{}",
                "true");
            InformationService.Usuarios.Add(nuevo);

            return InformationService.UsuarioDataHandler.SaveData(Configuracion.RutaUsuarios, InformationService.Usuarios);
        }

        // El nombre, el usuario y la contrasena no pueden estar vacios ni tener comas, porque la coma separa los datos en el CSV.
        private static bool TextosValidos(string nombre, string usuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                return false;
            }

            return !nombre.Contains(',') && !usuario.Contains(',') && !contrasena.Contains(',');
        }

        private static bool EstaEnRango(double valor, double minimo, double maximo)
        {
            return valor >= minimo && valor <= maximo;
        }

        // Lee un numero con decimales, con coma o con punto, y revisa que este dentro del rango.
        private static bool LeerEnRango(string texto, double minimo, double maximo, out double valor)
        {
            var limpio = texto.Trim().Replace(',', '.');

            return double.TryParse(limpio, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor)
                && EstaEnRango(valor, minimo, maximo);
        }

        // Revisa si el nombre de usuario ya lo tiene un usuario o un entrenador.
        private bool ExisteNombreDeUsuario(string nombreUsuario)
        {
            foreach (var existente in InformationService.Usuarios)
            {
                if (existente.NombreUsuario == nombreUsuario)
                {
                    return true;
                }
            }

            foreach (var existente in InformationService.Entrenadores)
            {
                if (existente.NombreUsuario == nombreUsuario)
                {
                    return true;
                }
            }

            return false;
        }
    }
}