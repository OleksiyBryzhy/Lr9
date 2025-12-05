using AutoMapper;
using BLL.DTOs.EmergencyEvent;
using Catalog.DAL.Entities;
using System.Linq;

namespace BLL.Profiles;

public class EmergencyEventProfile : Profile
{
    public EmergencyEventProfile()
    {
        CreateMap<EmergencyEvent, EmergencyEventDTO>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.EmergencyEventId))
            .ForMember(dest => dest.LocationIds, opt => opt.MapFrom(src => src.Locations != null ? src.Locations.Select(l => l.LocationId) : Enumerable.Empty<int>()));

        CreateMap<CreateEmergencyEventDTO, EmergencyEvent>()
            .ForMember(dest => dest.Locations, opt => opt.Ignore()); 

        CreateMap<UpdateEmergencyEventDTO, EmergencyEvent>()
            .ForMember(dest => dest.Locations, opt => opt.Ignore()); 
    }
}
