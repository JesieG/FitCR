using System.Globalization;
using FitCR.Modelo;

namespace FitCR.Controlador
{
    /// <summary>
    /// Cobra las mensualidades de los usuarios y lleva el control de sus pagos.
    /// </summary>
    public class PagosController
    {
        /// <summary>
        /// Monto de una mensualidad, en colones.
        /// </summary>
        public const decimal MontoMensualidad = 25000m;

        /// <summary>
        /// Dias de anticipacion con los que se avisa y se puede cobrar la siguiente mensualidad.
        /// </summary>
        public const int DiasDeAviso = 5;

        private const string FormatoFecha = "yyyy-MM-dd";

        /// <summary>
        /// Crea el controlador con el servicio que tiene los datos.
        /// </summary>
        public PagosController(InformationService informationService)
        {
            InformationService = informationService;
        }

        /// <summary>
        /// Servicio con la informacion del sistema.
        /// </summary>
        public InformationService InformationService { get; set; }

        /// <summary>
        /// Busca un pago por su identificador.
        /// </summary>
        /// <returns>El pago, o null si no existe.</returns>
        public Pago? BuscarPago(string idPago)
        {
            foreach (var pago in InformationService.Pagos)
            {
                if (pago.Id == idPago)
                {
                    return pago;
                }
            }

            return null;
        }

        /// <summary>
        /// Busca el nombre del usuario con ese identificador.
        /// </summary>
        /// <returns>El nombre, o un texto si el usuario ya no existe.</returns>
        public string BuscarNombreUsuario(string idUsuario)
        {
            foreach (var usuario in InformationService.Usuarios)
            {
                if (usuario.Id == idUsuario)
                {
                    return usuario.Nombre;
                }
            }

            return "un usuario";
        }

        /// <summary>
        /// Busca el ultimo pago del usuario, el que vence mas adelante.
        /// </summary>
        /// <returns>El pago, o null si el usuario nunca ha pagado.</returns>
        public Pago? BuscarUltimoPago(string idUsuario)
        {
            Pago? ultimo = null;

            foreach (var pago in InformationService.Pagos)
            {
                if (pago.IdUsuario == idUsuario && (ultimo == null || pago.FechaVencimiento > ultimo.FechaVencimiento))
                {
                    ultimo = pago;
                }
            }

            return ultimo;
        }

        /// <summary>
        /// Devuelve los pagos del usuario, del mas reciente al mas antiguo.
        /// </summary>
        public List<Pago> ObtenerPagosDeUsuario(string idUsuario)
        {
            var pagos = new List<Pago>();

            foreach (var pago in InformationService.Pagos)
            {
                if (pago.IdUsuario == idUsuario)
                {
                    pagos.Add(pago);
                }
            }

            pagos.Sort((a, b) => b.FechaPago.CompareTo(a.FechaPago));

            return pagos;
        }

        /// <summary>
        /// Indica si se le puede cobrar al usuario: nunca ha pagado, su mensualidad ya vencio
        /// o le faltan los dias de aviso o menos para vencer.
        /// </summary>
        public bool PuedeCobrarse(Usuario usuario)
        {
            var ultimo = BuscarUltimoPago(usuario.Id);

            return ultimo == null || ultimo.FechaVencimiento <= DateTime.Today.AddDays(DiasDeAviso);
        }

        /// <summary>
        /// Cobra una mensualidad al usuario y la guarda en el archivo. Si todavia tiene la mensualidad al dia,
        /// la nueva empieza cuando vence esa. Si ya vencio, empieza hoy.
        /// </summary>
        /// <returns>El pago registrado, o null si no hay usuario, no se le puede cobrar o no se pudo guardar.</returns>
        public Pago? Cobrar(Usuario? usuario)
        {
            if (usuario == null || !PuedeCobrarse(usuario))
            {
                return null;
            }

            var hoy = DateTime.Today;
            var ultimo = BuscarUltimoPago(usuario.Id);
            var inicio = ultimo != null && ultimo.FechaVencimiento > hoy ? ultimo.FechaVencimiento : hoy;

            var pago = new Pago(
                CalcularNuevoId().ToString(),
                usuario.Id,
                MontoMensualidad.ToString(CultureInfo.InvariantCulture),
                hoy.ToString(FormatoFecha, CultureInfo.InvariantCulture),
                inicio.AddMonths(1).ToString(FormatoFecha, CultureInfo.InvariantCulture));

            InformationService.Pagos.Add(pago);

            if (!InformationService.PagoDataHandler.SaveData(Configuracion.RutaPagos, InformationService.Pagos))
            {
                InformationService.Pagos.Remove(pago);
                return null;
            }

            return pago;
        }

        // El nuevo id es el mayor que ya existe mas uno.
        private int CalcularNuevoId()
        {
            var mayor = -1;

            foreach (var pago in InformationService.Pagos)
            {
                if (int.TryParse(pago.Id, out int id) && id > mayor)
                {
                    mayor = id;
                }
            }

            return mayor + 1;
        }
    }
}