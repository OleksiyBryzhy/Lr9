using AutoMapper;
using BLL.DTOs.Location;
using BLL.Services.Interfaces;
using Catalog.DAL.Entities;
using Catalog.DAL.UnitOfWork;
using System.Collections.Generic;

namespace BLL.Services;

public class LocationService : ILocationService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public LocationService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public void CreateLocation(CreateLocationDTO dto)
    {
        var entity = _mapper.Map<Location>(dto);
        _unit.Locations.Create(entity);
        _unit.Save();
    }

    public void UpdateLocation(int id, UpdateLocationDTO dto)
    {
        var entity = _unit.Locations.Get(id);
        if (entity == null) throw new Exception($"Location with Id {id} not found.");

        _mapper.Map(dto, entity);
        _unit.Locations.Update(entity);
        _unit.Save();
    }

    public void DeleteLocation(int id)
    {
        var entity = _unit.Locations.Get(id);
        if (entity == null) throw new Exception($"Location with Id {id} not found.");
        _unit.Locations.Delete(id);
        _unit.Save();
    }

    public IEnumerable<LocationDTO> GetAll()
    {
        var items = _unit.Locations.GetAll();
        return _mapper.Map<IEnumerable<LocationDTO>>(items);
    }

    public LocationDTO GetById(int id)
    {
        var e = _unit.Locations.Get(id);
        if (e == null) throw new Exception($"Location with Id {id} not found.");
        return _mapper.Map<LocationDTO>(e);
    }

    public IEnumerable<LocationDTO> FindByCity(string city)
    {
        var items = _unit.Locations.FindByCity(city);
        return _mapper.Map<IEnumerable<LocationDTO>>(items);
    }

    public LocationDTO FindByCoordinates(string coords)
    {
        var item = _unit.Locations.FindByCoordinates(coords);
        return item == null ? null : _mapper.Map<LocationDTO>(item);
    }
}
