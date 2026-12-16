using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IUsuario
    {
        // DEVUELVE NULL SI NO EXISTE O ESTA INACTIVO
        Usuario? obtenerPorCorreo(string correo);
    }
}
