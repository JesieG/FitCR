using System.Globalization;

namespace FitCR.Modelo
{
    /// <summary>
    /// Pago de una mensualidad de un usuario.
    /// </summary>
    public class Pago
    {
        /// <summary>
        /// Crea un pago a partir de los textos de una linea del CSV.
        /// </summary>
        public Pago(string id, string idUsuario, string monto, string fechaPago, string fechaVencimiento)
        {
            Id = id;
            IdUsuario = idUsuario;
            Monto = decimal.Parse(monto, CultureInfo.InvariantCulture);
            FechaPago = DateTime.Parse(fechaPago, CultureInfo.InvariantCulture);
            FechaVencimiento = DateTime.Parse(fechaVencimiento, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Identificador del pago.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Identificador del usuario que pago.
        /// </summary>
        public string IdUsuario { get; set; }

        /// <summary>
        /// Monto pagado en colones.
        /// </summary>
        public decimal Monto { get; set; }

        /// <summary>
        /// Fecha en que se hizo el pago.
        /// </summary>
        public DateTime FechaPago { get; set; }

        /// <summary>
        /// Fecha hasta la que cubre la mensualidad.
        /// </summary>
        public DateTime FechaVencimiento { get; set; }

        /// <summary>
        /// Convierte el pago en una linea del CSV.
        /// </summary>
        public override string ToString()
        {
            return Id + "," + IdUsuario + "," + Monto.ToString(CultureInfo.InvariantCulture) + "," +
                   FechaPago.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "," +
                   FechaVencimiento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}