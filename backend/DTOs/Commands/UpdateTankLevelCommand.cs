using System.ComponentModel.DataAnnotations;

namespace FarmTankMonitoring.Api.DTOs.Commands
{
    public class UpdateTankLevelCommand
    {
        [Required]
        public int TankId { get; set; }
        
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Level must be a positive number")]
        public double Level { get; set; }
        
        public DateTime? Timestamp { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
    }
}