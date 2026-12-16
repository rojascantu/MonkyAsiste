using MonkyAsiste.Domain.Entities;
using MonkyAsiste.Domain.Interfaces;

namespace MonkyAsiste.Application.Services
{
    public class RolService : IRolService
    {
        private readonly IRol rolRepo;
        public RolService(IRol rolRepo)
        {
            this.rolRepo = rolRepo;
        }

        public List<Rol> listar()
        {
            return rolRepo.listar();
        }
    }
}
