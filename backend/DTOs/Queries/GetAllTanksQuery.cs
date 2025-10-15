namespace FarmTankMonitoring.Api.DTOs.Queries
{
    public class GetAllTanksQuery
    {
        public bool IncludeInactive { get; set; } = false;
    }
}