using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmTankMonitoring.Api.Models
{
    public class SensorReading
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int TankId { get; set; }
        
        [Range(0, double.MaxValue)]
        public double Level { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        // Navigation property
        [ForeignKey(nameof(TankId))]
        public virtual Tank Tank { get; set; } = null!;
    }
}