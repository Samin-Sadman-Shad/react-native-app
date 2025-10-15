using FarmTankMonitoring.Api.Models;

namespace FarmTankMonitoring.Api.DTOs.Responses
{
    public class TankSummaryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Capacity { get; set; }
        public double CurrentLevel { get; set; }
        public double FillPercentage { get; set; }
        public TankStatus Status { get; set; }
        public DateTime LastUpdated { get; set; }
        public bool IsActive { get; set; }
    }
}