using FarmTankMonitoring.Api.Models;

namespace FarmTankMonitoring.Api.Repositories.Interfaces
{
    public interface ISensorReadingRepository
    {
        Task<SensorReading> CreateAsync(SensorReading reading);
        Task<IEnumerable<SensorReading>> GetByTankIdAsync(int tankId, int? limit = null);
        Task<SensorReading?> GetLatestByTankIdAsync(int tankId);
        Task<IEnumerable<SensorReading>> GetReadingsInDateRangeAsync(int tankId, DateTime from, DateTime to);
        Task<IEnumerable<SensorReading>> CreateBulkAsync(IEnumerable<SensorReading> readings);
    }
}