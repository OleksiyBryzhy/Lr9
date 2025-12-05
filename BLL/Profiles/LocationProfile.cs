using AutoMapper;
using BLL.DTOs.Location;
using Catalog.DAL.Entities;

namespace BLL.Profiles;

public class LocationProfile : Profile
{
    public LocationProfile()
    {
        CreateMap<Location, LocationDTO>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.LocationId));
        CreateMap<CreateLocationDTO, Location>();
        CreateMap<UpdateLocationDTO, Location>();
    }
}
