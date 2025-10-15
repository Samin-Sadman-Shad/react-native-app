using FarmTankMonitoring.Api.Models;

namespace FarmTankMonitoring.Api.DTOs.Responses
{
    public class TankDetailResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Capacity { get; set; }
        public double CurrentLevel { get; set; }
        public double CriticalLevel { get; set; }
        public double WarningLevel { get; set; }
        public double FillPercentage { get; set; }
        public TankStatus Status { get; set; }
        public DateTime LastUpdated { get; set; }
        public bool IsActive { get; set; }
        public List<SensorReadingResponse>? ReadingHistory { get; set; }
    }
    
    public class SensorReadingResponse
    {
        public int Id { get; set; }
        public double Level { get; set; }
        public DateTime Timestamp { get; set; }
        public string? Notes { get; set; }
    }
}