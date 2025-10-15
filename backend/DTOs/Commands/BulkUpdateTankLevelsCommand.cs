using System.ComponentModel.DataAnnotations;

namespace FarmTankMonitoring.Api.DTOs.Commands
{
    public class BulkUpdateTankLevelsCommand
    {
        [Required]
        public List<TankLevelUpdate> TankUpdates { get; set; } = new List<TankLevelUpdate>();
    }
    
    public class TankLevelUpdate
    {
        [Required]
        public int TankId { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public double Level { get; set; }
        
        public DateTime? Timestamp { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
    }
}