using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.Domain.Interfaces
{
    public interface IPerfilConductor
    {
        // SI AUN NO HAY PERFIL DEVUELVE UNO VACIO (Completo = false)
        PerfilConductor obtener(int empleadoID);

        void guardar(PerfilConductor perfil);

        void guardarFoto(int empleadoID, byte[] datos, string tipo);

        // NULL SI NO TIENE FOTO
        byte[]? obtenerFoto(int empleadoID, out string tipo);
    }
}
