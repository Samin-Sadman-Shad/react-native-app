using System.ComponentModel.DataAnnotations;

namespace FarmTankMonitoring.Api.DTOs.Commands
{
    public class CreateTankCommand
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;
        
        [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000 liters")]
        public double Capacity { get; set; } = 100.0;
        
        [Range(0, double.MaxValue)]
        public double InitialLevel { get; set; } = 0;
        
        [Range(0, double.MaxValue)]
        public double CriticalLevel { get; set; } = 20.0;
        
        [Range(0, double.MaxValue)]
        public double WarningLevel { get; set; } = 30.0;
    }
}