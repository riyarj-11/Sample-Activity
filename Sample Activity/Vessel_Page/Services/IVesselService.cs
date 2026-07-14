using Vessel_Page.Models;

namespace Vessel_Page.Services
{
    public interface IVesselService
    {
        Task<IEnumerable<Vessels>> GetAllVesselsAsync();
        Task<Vessels?> GetVesselByIdAsync(int id);
        Task CreateVesselAsync(Vessels vessel);
        Task UpdateVesselAsync(Vessels vessel);
        Task DeleteVesselAsync(int id);
    }
}