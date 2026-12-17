using MonkyAsiste.Application.Services;
using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class PerfilConductorModel
    {
        private readonly IPerfilConductorService perfilService;
        public PerfilConductorModel(IPerfilConductorService perfilService)
        {
            this.perfilService = perfilService;
        }

        public PerfilConductor obtener(int empleadoID) { return perfilService.obtener(empleadoID); }
        public string guardar(PerfilConductor perfil) { return perfilService.guardar(perfil); }
        public string guardarFoto(int empleadoID, byte[] datos) { return perfilService.guardarFoto(empleadoID, datos); }
        public byte[]? obtenerFoto(int empleadoID, out string tipo) { return perfilService.obtenerFoto(empleadoID, out tipo); }
    }
}
