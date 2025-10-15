namespace FarmTankMonitoring.Api.DTOs.Queries
{
    public class GetTankDetailQuery
    {
        public int TankId { get; set; }
        public bool IncludeReadingHistory { get; set; } = false;
        public int? LastNReadings { get; set; }
    }
}