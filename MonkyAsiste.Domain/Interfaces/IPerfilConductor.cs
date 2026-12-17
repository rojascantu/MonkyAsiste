using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IPerfilConductor
    {
        PerfilConductor obtener(int empleadoID);

        void guardar(PerfilConductor perfil);

        void guardarFoto(int empleadoID, byte[] datos, string tipo);

        byte[]? obtenerFoto(int empleadoID, out string tipo);
    }
}
