using FarmTankMonitoring.Api.Models;

namespace FarmTankMonitoring.Api.Repositories.Interfaces
{
    public interface ITankRepository
    {
        Task<IEnumerable<Tank>> GetAllAsync(bool includeInactive = false);
        Task<Tank?> GetByIdAsync(int id, bool includeReadings = false);
        Task<IEnumerable<Tank>> GetCriticalTanksAsync(bool includeWarning = true);
        Task<Tank> CreateAsync(Tank tank);
        Task<Tank> UpdateAsync(Tank tank);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Tank>> GetTanksByStatusAsync(TankStatus status);
    }
}