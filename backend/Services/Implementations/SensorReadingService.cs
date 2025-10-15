using AutoMapper;
using FarmTankMonitoring.Api.DTOs.Responses;
using FarmTankMonitoring.Api.Repositories.Interfaces;
using FarmTankMonitoring.Api.Services.Interfaces;

namespace FarmTankMonitoring.Api.Services.Implementations
{
    public class SensorReadingService : ISensorReadingService
    {
        private readonly ISensorReadingRepository _sensorReadingRepository;
        private readonly ITankRepository _tankRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<SensorReadingService> _logger;
        
        public SensorReadingService(
            ISensorReadingRepository sensorReadingRepository,
            ITankRepository tankRepository,
            IMapper mapper,
            ILogger<SensorReadingService> logger)
        {
            _sensorReadingRepository = sensorReadingRepository;
            _tankRepository = tankRepository;
            _mapper = mapper;
            _logger = logger;
        }
        
        public async Task<ApiResponse<IEnumerable<SensorReadingResponse>>> GetTankReadingHistoryAsync(int tankId, int? limit = null)
        {
            try
            {
                var tankExists = await _tankRepository.ExistsAsync(tankId);
                
                if (!tankExists)
                {
                    return ApiResponse<IEnumerable<SensorReadingResponse>>.ErrorResponse("Tank not found");
                }
                
                var readings = await _sensorReadingRepository.GetByTankIdAsync(tankId, limit);
                var response = _mapper.Map<IEnumerable<SensorReadingResponse>>(readings);
                
                _logger.LogInformation("Retrieved {Count} readings for tank {TankId}", readings.Count(), tankId);
                return ApiResponse<IEnumerable<SensorReadingResponse>>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving reading history for tank {TankId}", tankId);
                return ApiResponse<IEnumerable<SensorReadingResponse>>.ErrorResponse("Failed to retrieve reading history");
            }
        }
        
        public async Task<ApiResponse<SensorReadingResponse>> GetLatestReadingAsync(int tankId)
        {
            try
            {
                var tankExists = await _tankRepository.ExistsAsync(tankId);
                
                if (!tankExists)
                {
                    return ApiResponse<SensorReadingResponse>.ErrorResponse("Tank not found");
                }
                
                var reading = await _sensorReadingRepository.GetLatestByTankIdAsync(tankId);
                
                if (reading == null)
                {
                    return ApiResponse<SensorReadingResponse>.ErrorResponse("No readings found for this tank");
                }
                
                var response = _mapper.Map<SensorReadingResponse>(reading);
                
                _logger.LogInformation("Retrieved latest reading for tank {TankId}", tankId);
                return ApiResponse<SensorReadingResponse>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving latest reading for tank {TankId}", tankId);
                return ApiResponse<SensorReadingResponse>.ErrorResponse("Failed to retrieve latest reading");
            }
        }
        
        public async Task<ApiResponse<IEnumerable<SensorReadingResponse>>> GetReadingsInDateRangeAsync(int tankId, DateTime from, DateTime to)
        {
            try
            {
                var tankExists = await _tankRepository.ExistsAsync(tankId);
                
                if (!tankExists)
                {
                    return ApiResponse<IEnumerable<SensorReadingResponse>>.ErrorResponse("Tank not found");
                }
                
                if (from > to)
                {
                    return ApiResponse<IEnumerable<SensorReadingResponse>>.ErrorResponse("From date cannot be greater than to date");
                }
                
                var readings = await _sensorReadingRepository.GetReadingsInDateRangeAsync(tankId, from, to);
                var response = _mapper.Map<IEnumerable<SensorReadingResponse>>(readings);
                
                _logger.LogInformation("Retrieved {Count} readings for tank {TankId} between {From} and {To}", 
                    readings.Count(), tankId, from, to);
                return ApiResponse<IEnumerable<SensorReadingResponse>>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving readings for tank {TankId} in date range", tankId);
                return ApiResponse<IEnumerable<SensorReadingResponse>>.ErrorResponse("Failed to retrieve readings in date range");
            }
        }
    }
}