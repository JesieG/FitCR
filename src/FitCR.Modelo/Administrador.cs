using FitCR.Modelo.Enums;

namespace FitCR.Modelo
{
    /// <summary>
    /// Administrador del gimnasio.
    /// </summary>
    public class Administrador : Persona
    {
        /// <summary>
        /// Crea un administrador a partir de los textos de una linea del CSV.
        /// </summary>
        public Administrador(string id, string nombre, string usuario, string contrasena)
        {
            Id = id;
            Nombre = nombre;
            NombreUsuario = usuario;
            Contrasena = contrasena;
            Rol = Rol.Administrador;
        }

        /// <summary>
        /// Nombre con el que el administrador inicia sesion.
        /// </summary>
        public string NombreUsuario { get; set; }

        /// <summary>
        /// Contrasena del administrador.
        /// </summary>
        public string Contrasena { get; set; }
    }
}