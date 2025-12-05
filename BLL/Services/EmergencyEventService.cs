using AutoMapper;
using BLL.DTOs.EmergencyEvent;
using BLL.Services.Interfaces;
using Catalog.DAL.Entities;
using Catalog.DAL.UnitOfWork;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services;

public class EmergencyEventService : IEmergencyEventService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public EmergencyEventService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public void CreateEvent(CreateEmergencyEventDTO dto)
    {
        var entity = _mapper.Map<EmergencyEvent>(dto);

        // Associate locations
        var locations = dto.LocationIds?
            .Select(id => _unit.Locations.Get(id))
            .Where(l => l != null)
            .ToList();

        if (dto.LocationIds != null && dto.LocationIds.Any() && (locations == null || locations.Count() != dto.LocationIds.Count()))
            throw new Exception("One or more provided LocationIds were not found.");

        entity.Locations = locations;

        _unit.EmergencyEvents.Create(entity);
        _unit.Save();
    }

    public void UpdateEvent(int id, UpdateEmergencyEventDTO dto)
    {
        var entity = _unit.EmergencyEvents.Get(id);
        if (entity == null) throw new Exception($"EmergencyEvent with id {id} doesn't exist in db. Id: {id}");

        // map scalar props
        _mapper.Map(dto, entity);

        // update locations
        var locations = dto.LocationIds?
            .Select(lid => _unit.Locations.Get(lid))
            .Where(l => l != null)
            .ToList();

        if (dto.LocationIds != null && dto.LocationIds.Any() && (locations == null || locations.Count() != dto.LocationIds.Count()))
            throw new Exception("One or more provided LocationIds were not found.");

        entity.Locations = locations;

        _unit.EmergencyEvents.Update(entity);
        _unit.Save();
    }

    public void DeleteEvent(int id)
    {
        var entity = _unit.EmergencyEvents.Get(id);
        if (entity == null) throw new Exception($"EmergencyEvent with id {id} doesn't exist in db. Id: {id}");
        _unit.EmergencyEvents.Delete(id);
        _unit.Save();
    }

    public IEnumerable<EmergencyEventDTO> GetAll()
    {
        var items = _unit.EmergencyEvents.GetAll();
        return _mapper.Map<IEnumerable<EmergencyEventDTO>>(items);
    }

    public EmergencyEventDTO GetById(int id)
    {
        var e = _unit.EmergencyEvents.Get(id);
        if (e == null) throw new Exception($"EmergencyEvent with id {id} doesn't exist in db. Id: {id}");
        return _mapper.Map<EmergencyEventDTO>(e);
    }

    public IEnumerable<EmergencyEventDTO> GetActive()
    {
        var items = _unit.EmergencyEvents.GetActive();
        return _mapper.Map<IEnumerable<EmergencyEventDTO>>(items);
    }

    public IEnumerable<EmergencyEventDTO> FindByType(string type)
    {
        var items = _unit.EmergencyEvents.FindByType(type);
        return _mapper.Map<IEnumerable<EmergencyEventDTO>>(items);
    }

    public IEnumerable<EmergencyEventDTO> GetByRegion(string region)
    {
        var items = _unit.EmergencyEvents.GetByRegion(region);
        return _mapper.Map<IEnumerable<EmergencyEventDTO>>(items);
    }
}
