using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Application.Services
{
    public interface IPerfilConductorService
    {
        PerfilConductor obtener(int empleadoID);

        // DEVUELVE "" SI SE GUARDO, O EL MENSAJE DE ERROR
        string guardar(PerfilConductor perfil);

        // DEVUELVE "" SI SE GUARDO, O EL MENSAJE DE ERROR
        string guardarFoto(int empleadoID, byte[] datos);

        byte[]? obtenerFoto(int empleadoID, out string tipo);
    }
}
