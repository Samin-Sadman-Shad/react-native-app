using Microsoft.AspNetCore.Mvc;
using FarmTankMonitoring.Api.DTOs.Commands;
using FarmTankMonitoring.Api.DTOs.Queries;
using FarmTankMonitoring.Api.DTOs.Responses;
using FarmTankMonitoring.Api.Services.Interfaces;

namespace FarmTankMonitoring.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TanksController : ControllerBase
    {
        private readonly ITankService _tankService;
        private readonly ILogger<TanksController> _logger;
        
        public TanksController(ITankService tankService, ILogger<TanksController> logger)
        {
            _tankService = tankService;
            _logger = logger;
        }
        
        /// <summary>
        /// Get all tanks
        /// </summary>
        /// <param name="includeInactive">Include inactive tanks in the result</param>
        /// <returns>List of all tanks</returns>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<TankSummaryResponse>>>> GetAllTanks(
            [FromQuery] bool includeInactive = false)
        {
            var query = new GetAllTanksQuery { IncludeInactive = includeInactive };
            var result = await _tankService.GetAllTanksAsync(query);
            
            return result.Success ? Ok(result) : BadRequest(result);
        }
        
        /// <summary>
        /// Get tanks in critical state (low levels requiring attention)
        /// </summary>
        /// <param name="includeWarning">Include tanks in warning state</param>
        /// <returns>List of critical tanks</returns>
        [HttpGet("critical")]
        public async Task<ActionResult<ApiResponse<IEnumerable<TankSummaryResponse>>>> GetCriticalTanks(
            [FromQuery] bool includeWarning = true)
        {
            var query = new GetCriticalTanksQuery { IncludeWarning = includeWarning };
            var result = await _tankService.GetCriticalTanksAsync(query);
            
            return result.Success ? Ok(result) : BadRequest(result);
        }
        
        /// <summary>
        /// Get detailed information about a specific tank
        /// </summary>
        /// <param name="id">Tank ID</param>
        /// <param name="includeHistory">Include reading history</param>
        /// <param name="lastNReadings">Number of recent readings to include</param>
        /// <returns>Tank detail information</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<TankDetailResponse>>> GetTankDetail(
            int id, 
            [FromQuery] bool includeHistory = false,
            [FromQuery] int? lastNReadings = null)
        {
            var query = new GetTankDetailQuery 
            { 
                TankId = id, 
                IncludeReadingHistory = includeHistory,
                LastNReadings = lastNReadings
            };
            
            var result = await _tankService.GetTankDetailAsync(query);
            
            if (!result.Success && result.Message == "Tank not found")
            {
                return NotFound(result);
            }
            
            return result.Success ? Ok(result) : BadRequest(result);
        }
        
        /// <summary>
        /// Create a new tank
        /// </summary>
        /// <param name="command">Tank creation details</param>
        /// <returns>Created tank information</returns>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<TankDetailResponse>>> CreateTank(
            [FromBody] CreateTankCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var result = await _tankService.CreateTankAsync(command);
            
            if (result.Success)
            {
                return CreatedAtAction(nameof(GetTankDetail), new { id = result.Data!.Id }, result);
            }
            
            return BadRequest(result);
        }
        
        /// <summary>
        /// Update tank level with new sensor reading
        /// </summary>
        /// <param name="command">Tank level update details</param>
        /// <returns>Updated tank information</returns>
        [HttpPut("level")]
        public async Task<ActionResult<ApiResponse<TankSummaryResponse>>> UpdateTankLevel(
            [FromBody] UpdateTankLevelCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var result = await _tankService.UpdateTankLevelAsync(command);
            
            if (!result.Success && result.Message == "Tank not found")
            {
                return NotFound(result);
            }
            
            return result.Success ? Ok(result) : BadRequest(result);
        }
        
        /// <summary>
        /// Bulk update multiple tank levels
        /// </summary>
        /// <param name="command">Bulk update details</param>
        /// <returns>List of updated tanks</returns>
        [HttpPut("levels/bulk")]
        public async Task<ActionResult<ApiResponse<IEnumerable<TankSummaryResponse>>>> BulkUpdateTankLevels(
            [FromBody] BulkUpdateTankLevelsCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var result = await _tankService.BulkUpdateTankLevelsAsync(command);
            
            return result.Success ? Ok(result) : BadRequest(result);
        }
        
        /// <summary>
        /// Delete a tank (soft delete)
        /// </summary>
        /// <param name="id">Tank ID</param>
        /// <returns>Success status</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteTank(int id)
        {
            var result = await _tankService.DeleteTankAsync(id);
            
            if (!result.Success && result.Message == "Tank not found")
            {
                return NotFound(result);
            }
            
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}