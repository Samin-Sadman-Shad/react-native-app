using AutoMapper;
using FarmTankMonitoring.Api.Models;
using FarmTankMonitoring.Api.DTOs.Commands;
using FarmTankMonitoring.Api.DTOs.Responses;

namespace FarmTankMonitoring.Api.Mappings
{
    public class TankMappingProfile : Profile
    {
        public TankMappingProfile()
        {
            // Tank to TankSummaryResponse
            CreateMap<Tank, TankSummaryResponse>();
            
            // Tank to TankDetailResponse
            CreateMap<Tank, TankDetailResponse>()
                .ForMember(dest => dest.ReadingHistory, opt => opt.MapFrom(src => src.SensorReadings));
            
            // SensorReading to SensorReadingResponse
            CreateMap<SensorReading, SensorReadingResponse>();
            
            // CreateTankCommand to Tank
            CreateMap<CreateTankCommand, Tank>()
                .ForMember(dest => dest.CurrentLevel, opt => opt.MapFrom(src => src.InitialLevel))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.LastUpdated, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.SensorReadings, opt => opt.Ignore());
            
            // UpdateTankLevelCommand to SensorReading
            CreateMap<UpdateTankLevelCommand, SensorReading>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Tank, opt => opt.Ignore())
                .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(src => src.Timestamp ?? DateTime.UtcNow));
        }
    }
}