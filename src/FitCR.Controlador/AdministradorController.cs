using FitCR.Modelo;

namespace FitCR.Controlador
{
    /// <summary>
    /// Acciones del administrador sobre los usuarios.
    /// </summary>
    public class AdministradorController
    {
        public AdministradorController(InformationService informationService)
        {
            InformationService = informationService;
        }

        public InformationService InformationService { get; }

        /// <summary>
        /// Cambia la contrasena de un usuario y la guarda. Devuelve false si no se pudo cambiar.
        /// </summary>
        public bool ResetearContrasena(string idUsuario, string nuevaContrasena)
        {
            if (string.IsNullOrWhiteSpace(nuevaContrasena) || nuevaContrasena.Contains(','))
            {
                return false;
            }

            var usuario = BuscarUsuario(idUsuario);

            if (usuario == null)
            {
                return false;
            }

            var contrasenaAnterior = usuario.Contrasena;
            usuario.Contrasena = nuevaContrasena.Trim();

            if (!InformationService.UsuarioDataHandler.SaveData(Configuracion.RutaUsuarios, InformationService.Usuarios))
            {
                usuario.Contrasena = contrasenaAnterior;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Activa o desactiva a un usuario y lo guarda. Devuelve false si no se pudo cambiar.
        /// </summary>
        public bool CambiarEstadoDeUsuario(string idUsuario, bool activo)
        {
            var usuario = BuscarUsuario(idUsuario);

            if (usuario == null)
            {
                return false;
            }

            var estadoAnterior = usuario.Activo;
            usuario.Activo = activo;

            if (!InformationService.UsuarioDataHandler.SaveData(Configuracion.RutaUsuarios, InformationService.Usuarios))
            {
                usuario.Activo = estadoAnterior;
                return false;
            }

            return true;
        }

        // Busca el usuario con ese id. Devuelve null si no existe.
        private Usuario? BuscarUsuario(string idUsuario)
        {
            foreach (var usuario in InformationService.Usuarios)
            {
                if (usuario.Id == idUsuario)
                {
                    return usuario;
                }
            }

            return null;
        }
    }
}