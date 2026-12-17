using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;

namespace MonkyAsiste.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuario usuarioRepo;
        public UsuarioService(IUsuario usuarioRepo)
        {
            this.usuarioRepo = usuarioRepo;
        }

        public Usuario? validarLogin(string correo, string clave)
        {
            Usuario? usuario = usuarioRepo.obtenerPorCorreo(correo);
            if (usuario == null)
                return null;

            // Compara la contraseña escrita con la encriptada
            bool claveCorrecta = BCrypt.Net.BCrypt.Verify(clave, usuario.Clave);
            if (!claveCorrecta)
                return null;

            usuario.Clave = "";
            return usuario;
        }
    }
}
