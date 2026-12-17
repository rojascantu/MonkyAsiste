using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IUsuario
    {
        Usuario? obtenerPorCorreo(string correo);
    }
}
