using FarmTankMonitoring.Api.DTOs.Commands;
using FarmTankMonitoring.Api.DTOs.Queries;
using FarmTankMonitoring.Api.DTOs.Responses;

namespace FarmTankMonitoring.Api.Services.Interfaces
{
    public interface ITankService
    {
        Task<ApiResponse<IEnumerable<TankSummaryResponse>>> GetAllTanksAsync(GetAllTanksQuery query);
        Task<ApiResponse<IEnumerable<TankSummaryResponse>>> GetCriticalTanksAsync(GetCriticalTanksQuery query);
        Task<ApiResponse<TankDetailResponse>> GetTankDetailAsync(GetTankDetailQuery query);
        Task<ApiResponse<TankDetailResponse>> CreateTankAsync(CreateTankCommand command);
        Task<ApiResponse<TankSummaryResponse>> UpdateTankLevelAsync(UpdateTankLevelCommand command);
        Task<ApiResponse<IEnumerable<TankSummaryResponse>>> BulkUpdateTankLevelsAsync(BulkUpdateTankLevelsCommand command);
        Task<ApiResponse<bool>> DeleteTankAsync(int id);
    }
}