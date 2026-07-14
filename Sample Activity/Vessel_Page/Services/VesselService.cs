using Vessel_Page.Models;
using Vessel_Page.Repositories;

namespace Vessel_Page.Services
{
    public class VesselService : IVesselService
    {
        private readonly IVesselRepository _repo;
        public VesselService(IVesselRepository repo) => _repo = repo;

        public Task<IEnumerable<Vessels>> GetAllVesselsAsync() => _repo.GetAllAsync();
        public Task<Vessels?> GetVesselByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task CreateVesselAsync(Vessels vessel) => _repo.AddAsync(vessel);
        public Task UpdateVesselAsync(Vessels vessel) => _repo.UpdateAsync(vessel);
        public Task DeleteVesselAsync(int id) => _repo.DeleteAsync(id);
    }
}