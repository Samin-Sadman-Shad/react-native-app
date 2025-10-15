using System.ComponentModel.DataAnnotations;

namespace FarmTankMonitoring.Api.Models
{
    public class Tank
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Range(1, 1000)]
        public double Capacity { get; set; } = 100.0; // Default 100L capacity
        
        [Range(0, double.MaxValue)]
        public double CurrentLevel { get; set; }
        
        [Range(0, double.MaxValue)]
        public double CriticalLevel { get; set; } = 20.0; // Default 20L critical level
        
        [Range(0, double.MaxValue)]
        public double WarningLevel { get; set; } = 30.0; // Default 30L warning level
        
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true;
        
        // Navigation property
        public virtual ICollection<SensorReading> SensorReadings { get; set; } = new List<SensorReading>();
        
        // Calculated properties
        public double FillPercentage => Capacity > 0 ? (CurrentLevel / Capacity) * 100 : 0;
        
        public TankStatus Status
        {
            get
            {
                if (CurrentLevel <= CriticalLevel)
                    return TankStatus.Critical;
                if (CurrentLevel <= WarningLevel)
                    return TankStatus.Warning;
                return TankStatus.Normal;
            }
        }
    }
    
    public enum TankStatus
    {
        Normal = 0,
        Warning = 1,
        Critical = 2
    }
}