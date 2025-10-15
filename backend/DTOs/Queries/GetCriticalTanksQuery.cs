namespace FarmTankMonitoring.Api.DTOs.Queries
{
    public class GetCriticalTanksQuery
    {
        public bool IncludeWarning { get; set; } = true;
    }
}