namespace FitCR.Modelo.Enums
{
    /// <summary>
    /// Estandariza los roles de las personas en la aplicacion.
    /// </summary>
    public enum Rol
    {
        /// <summary>
        /// Persona que usa la aplicacion del gimnasio.
        /// </summary>
        Usuario = 0,

        /// <summary>
        /// Entrenador del gimnasio o personal.
        /// </summary>
        Entrenador = 1,

        /// <summary>
        /// Persona que administra el gimnasio: cobra mensualidades y da mantenimiento a las cuentas.
        /// </summary>
        Administrador = 2
    }
}