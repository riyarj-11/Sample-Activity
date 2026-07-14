using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using Vessel_Page.Models;

namespace Vessel_Page.Repositories
{
    public class VesselRepository : IVesselRepository
    {
        private readonly string _connectionString;

        public VesselRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Vessels>> GetAllAsync()
        {
            using var conn = Connection;
            return await conn.QueryAsync<Vessels>(
                "sp_GetAllVessels", commandType: CommandType.StoredProcedure);
        }

        public async Task<Vessels?> GetByIdAsync(int id)
        {
            using var conn = Connection;
            return await conn.QueryFirstOrDefaultAsync<Vessels>(
                "sp_GetVesselById", new { VesselId = id }, commandType: CommandType.StoredProcedure);
        }

        public async Task AddAsync(Vessels vessel)
        {
            using var conn = Connection;
            await conn.ExecuteAsync("sp_AddVessel", new
            {
                vessel.Name, vessel.IMO, vessel.CallSign, vessel.MMSI
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task UpdateAsync(Vessels vessel)
        {
            using var conn = Connection;
            await conn.ExecuteAsync("sp_UpdateVessel", new
            {
                vessel.VesselId, vessel.Name, vessel.IMO, vessel.CallSign, vessel.MMSI
            }, commandType: CommandType.StoredProcedure);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = Connection;
            await conn.ExecuteAsync("sp_DeleteVessel", new { VesselId = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}