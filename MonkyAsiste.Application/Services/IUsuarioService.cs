using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Application.Services
{
    public interface IUsuarioService
    {
        Usuario? validarLogin(string correo, string clave);
    }
}
