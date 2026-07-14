using Vessel_Page.Models;

namespace Vessel_Page.Repositories
{
    public interface IVesselRepository
    {
        Task<IEnumerable<Vessels>> GetAllAsync();
        Task<Vessels?> GetByIdAsync(int id);
        Task AddAsync(Vessels vessel);
        Task UpdateAsync(Vessels vessel);
        Task DeleteAsync(int id);
    }
}