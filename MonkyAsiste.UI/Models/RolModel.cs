using MonkyAsiste.Application.Services;
using MonkyAsiste.Domain.Entities;

namespace MonkyAsiste.UI.Models
{
    public class RolModel
    {
        private readonly IRolService rolService;
        public RolModel(IRolService rolService)
        {
            this.rolService = rolService;
        }

        public List<Rol> listar()
        {
            return rolService.listar();
        }
    }
}
