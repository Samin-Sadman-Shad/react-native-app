using Microsoft.AspNetCore.Mvc;
using FarmTankMonitoring.Api.DTOs.Responses;
using FarmTankMonitoring.Api.Services.Interfaces;

namespace FarmTankMonitoring.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorReadingsController : ControllerBase
    {
        private readonly ISensorReadingService _sensorReadingService;
        private readonly ILogger<SensorReadingsController> _logger;
        
        public SensorReadingsController(
            ISensorReadingService sensorReadingService, 
            ILogger<SensorReadingsController> logger)
        {
            _sensorReadingService = sensorReadingService;
            _logger = logger;
        }
        
        /// <summary>
        /// Get reading history for a specific tank
        /// </summary>
        /// <param name="tankId">Tank ID</param>
        /// <param name="limit">Maximum number of readings to return</param>
        /// <returns>List of sensor readings</returns>
        [HttpGet("tank/{tankId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<SensorReadingResponse>>>> GetTankReadingHistory(
            int tankId, 
            [FromQuery] int? limit = null)
        {
            var result = await _sensorReadingService.GetTankReadingHistoryAsync(tankId, limit);
            
            if (!result.Success && result.Message == "Tank not found")
            {
                return NotFound(result);
            }
            
            return result.Success ? Ok(result) : BadRequest(result);
        }
        
        /// <summary>
        /// Get the latest reading for a specific tank
        /// </summary>
        /// <param name="tankId">Tank ID</param>
        /// <returns>Latest sensor reading</returns>
        [HttpGet("tank/{tankId}/latest")]
        public async Task<ActionResult<ApiResponse<SensorReadingResponse>>> GetLatestReading(int tankId)
        {
            var result = await _sensorReadingService.GetLatestReadingAsync(tankId);
            
            if (!result.Success && result.Message == "Tank not found")
            {
                return NotFound(result);
            }
            
            return result.Success ? Ok(result) : BadRequest(result);
        }
        
        /// <summary>
        /// Get readings for a tank within a specific date range
        /// </summary>
        /// <param name="tankId">Tank ID</param>
        /// <param name="from">Start date</param>
        /// <param name="to">End date</param>
        /// <returns>List of sensor readings within date range</returns>
        [HttpGet("tank/{tankId}/range")]
        public async Task<ActionResult<ApiResponse<IEnumerable<SensorReadingResponse>>>> GetReadingsInDateRange(
            int tankId,
            [FromQuery] DateTime from,
            [FromQuery] DateTime to)
        {
            var result = await _sensorReadingService.GetReadingsInDateRangeAsync(tankId, from, to);
            
            if (!result.Success && result.Message == "Tank not found")
            {
                return NotFound(result);
            }
            
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}