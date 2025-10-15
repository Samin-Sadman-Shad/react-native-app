using FarmTankMonitoring.Api.DTOs.Responses;

namespace FarmTankMonitoring.Api.Services.Interfaces
{
    public interface ISensorReadingService
    {
        Task<ApiResponse<IEnumerable<SensorReadingResponse>>> GetTankReadingHistoryAsync(int tankId, int? limit = null);
        Task<ApiResponse<SensorReadingResponse>> GetLatestReadingAsync(int tankId);
        Task<ApiResponse<IEnumerable<SensorReadingResponse>>> GetReadingsInDateRangeAsync(int tankId, DateTime from, DateTime to);
    }
}