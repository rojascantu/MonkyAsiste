using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Application.Services
{
    public interface IPerfilConductorService
    {
        PerfilConductor obtener(int empleadoID);

        string guardar(PerfilConductor perfil);

        string guardarFoto(int empleadoID, byte[] datos);

        byte[]? obtenerFoto(int empleadoID, out string tipo);
    }
}
