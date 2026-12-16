using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Application.Services
{
    public interface IUsuarioService
    {
        // DEVUELVE EL USUARIO SI CORREO Y CLAVE SON CORRECTOS; SI NO, NULL
        Usuario? validarLogin(string correo, string clave);
    }
}
