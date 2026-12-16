using MonkyAsiste.Application.Services;
using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class UsuarioModel
    {
        private readonly IUsuarioService usuarioService;
        public UsuarioModel(IUsuarioService usuarioService)
        {
            this.usuarioService = usuarioService;
        }

        public Usuario? validarLogin(string correo, string clave)
        {
            return usuarioService.validarLogin(correo, clave);
        }
    }
}
