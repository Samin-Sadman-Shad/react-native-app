using AutoMapper;
using FarmTankMonitoring.Api.DTOs.Commands;
using FarmTankMonitoring.Api.DTOs.Queries;
using FarmTankMonitoring.Api.DTOs.Responses;
using FarmTankMonitoring.Api.Models;
using FarmTankMonitoring.Api.Repositories.Interfaces;
using FarmTankMonitoring.Api.Services.Interfaces;

namespace FarmTankMonitoring.Api.Services.Implementations
{
    public class TankService : ITankService
    {
        private readonly ITankRepository _tankRepository;
        private readonly ISensorReadingRepository _sensorReadingRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<TankService> _logger;
        
        public TankService(
            ITankRepository tankRepository,
            ISensorReadingRepository sensorReadingRepository,
            IMapper mapper,
            ILogger<TankService> logger)
        {
            _tankRepository = tankRepository;
            _sensorReadingRepository = sensorReadingRepository;
            _mapper = mapper;
            _logger = logger;
        }
        
        public async Task<ApiResponse<IEnumerable<TankSummaryResponse>>> GetAllTanksAsync(GetAllTanksQuery query)
        {
            try
            {
                var tanks = await _tankRepository.GetAllAsync(query.IncludeInactive);
                var response = _mapper.Map<IEnumerable<TankSummaryResponse>>(tanks);
                
                _logger.LogInformation("Retrieved {Count} tanks", tanks.Count());
                return ApiResponse<IEnumerable<TankSummaryResponse>>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all tanks");
                return ApiResponse<IEnumerable<TankSummaryResponse>>.ErrorResponse("Failed to retrieve tanks");
            }
        }
        
        public async Task<ApiResponse<IEnumerable<TankSummaryResponse>>> GetCriticalTanksAsync(GetCriticalTanksQuery query)
        {
            try
            {
                var tanks = await _tankRepository.GetCriticalTanksAsync(query.IncludeWarning);
                var response = _mapper.Map<IEnumerable<TankSummaryResponse>>(tanks);
                
                _logger.LogInformation("Retrieved {Count} critical tanks", tanks.Count());
                return ApiResponse<IEnumerable<TankSummaryResponse>>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving critical tanks");
                return ApiResponse<IEnumerable<TankSummaryResponse>>.ErrorResponse("Failed to retrieve critical tanks");
            }
        }
        
        public async Task<ApiResponse<TankDetailResponse>> GetTankDetailAsync(GetTankDetailQuery query)
        {
            try
            {
                var tank = await _tankRepository.GetByIdAsync(query.TankId, query.IncludeReadingHistory);
                
                if (tank == null)
                {
                    return ApiResponse<TankDetailResponse>.ErrorResponse("Tank not found");
                }
                
                var response = _mapper.Map<TankDetailResponse>(tank);
                
                // If reading history is requested but not included in the tank entity
                if (query.IncludeReadingHistory && (response.ReadingHistory == null || !response.ReadingHistory.Any()))
                {
                    var readings = await _sensorReadingRepository.GetByTankIdAsync(query.TankId, query.LastNReadings);
                    response.ReadingHistory = _mapper.Map<List<SensorReadingResponse>>(readings);
                }
                
                _logger.LogInformation("Retrieved tank detail for tank {TankId}", query.TankId);
                return ApiResponse<TankDetailResponse>.SuccessResponse(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tank detail for tank {TankId}", query.TankId);
                return ApiResponse<TankDetailResponse>.ErrorResponse("Failed to retrieve tank detail");
            }
        }
        
        public async Task<ApiResponse<TankDetailResponse>> CreateTankAsync(CreateTankCommand command)
        {
            try
            {
                var tank = _mapper.Map<Tank>(command);
                var createdTank = await _tankRepository.CreateAsync(tank);
                
                // Create initial sensor reading
                var initialReading = new SensorReading
                {
                    TankId = createdTank.Id,
                    Level = command.InitialLevel,
                    Timestamp = DateTime.UtcNow,
                    Notes = "Initial reading"
                };
                
                await _sensorReadingRepository.CreateAsync(initialReading);
                
                var response = _mapper.Map<TankDetailResponse>(createdTank);
                
                _logger.LogInformation("Created new tank {TankId} with name {TankName}", createdTank.Id, createdTank.Name);
                return ApiResponse<TankDetailResponse>.SuccessResponse(response, "Tank created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating tank {TankName}", command.Name);
                return ApiResponse<TankDetailResponse>.ErrorResponse("Failed to create tank");
            }
        }
        
        public async Task<ApiResponse<TankSummaryResponse>> UpdateTankLevelAsync(UpdateTankLevelCommand command)
        {
            try
            {
                var tank = await _tankRepository.GetByIdAsync(command.TankId);
                
                if (tank == null)
                {
                    return ApiResponse<TankSummaryResponse>.ErrorResponse("Tank not found");
                }
                
                // Create sensor reading
                var sensorReading = _mapper.Map<SensorReading>(command);
                await _sensorReadingRepository.CreateAsync(sensorReading);
                
                // Update tank current level
                tank.CurrentLevel = command.Level;
                var updatedTank = await _tankRepository.UpdateAsync(tank);
                
                var response = _mapper.Map<TankSummaryResponse>(updatedTank);
                
                _logger.LogInformation("Updated tank {TankId} level to {Level}", command.TankId, command.Level);
                return ApiResponse<TankSummaryResponse>.SuccessResponse(response, "Tank level updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating tank {TankId} level", command.TankId);
                return ApiResponse<TankSummaryResponse>.ErrorResponse("Failed to update tank level");
            }
        }
        
        public async Task<ApiResponse<IEnumerable<TankSummaryResponse>>> BulkUpdateTankLevelsAsync(BulkUpdateTankLevelsCommand command)
        {
            try
            {
                var updatedTanks = new List<Tank>();
                var sensorReadings = new List<SensorReading>();
                
                foreach (var update in command.TankUpdates)
                {
                    var tank = await _tankRepository.GetByIdAsync(update.TankId);
                    
                    if (tank != null)
                    {
                        tank.CurrentLevel = update.Level;
                        updatedTanks.Add(tank);
                        
                        sensorReadings.Add(new SensorReading
                        {
                            TankId = update.TankId,
                            Level = update.Level,
                            Timestamp = update.Timestamp ?? DateTime.UtcNow,
                            Notes = update.Notes
                        });
                    }
                }
                
                // Bulk create sensor readings
                await _sensorReadingRepository.CreateBulkAsync(sensorReadings);
                
                // Update tanks
                foreach (var tank in updatedTanks)
                {
                    await _tankRepository.UpdateAsync(tank);
                }
                
                var response = _mapper.Map<IEnumerable<TankSummaryResponse>>(updatedTanks);
                
                _logger.LogInformation("Bulk updated {Count} tanks", updatedTanks.Count);
                return ApiResponse<IEnumerable<TankSummaryResponse>>.SuccessResponse(response, "Tank levels updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk updating tank levels");
                return ApiResponse<IEnumerable<TankSummaryResponse>>.ErrorResponse("Failed to bulk update tank levels");
            }
        }
        
        public async Task<ApiResponse<bool>> DeleteTankAsync(int id)
        {
            try
            {
                var exists = await _tankRepository.ExistsAsync(id);
                
                if (!exists)
                {
                    return ApiResponse<bool>.ErrorResponse("Tank not found");
                }
                
                var result = await _tankRepository.DeleteAsync(id);
                
                _logger.LogInformation("Deleted tank {TankId}", id);
                return ApiResponse<bool>.SuccessResponse(result, "Tank deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tank {TankId}", id);
                return ApiResponse<bool>.ErrorResponse("Failed to delete tank");
            }
        }
    }
}