using BLL.DTOs.Location;
using System.Collections.Generic;

namespace BLL.Services.Interfaces;

public interface ILocationService
{
    void CreateLocation(CreateLocationDTO dto);
    void UpdateLocation(int id, UpdateLocationDTO dto);
    void DeleteLocation(int id);
    IEnumerable<LocationDTO> GetAll();
    LocationDTO GetById(int id);
    IEnumerable<LocationDTO> FindByCity(string city);
    LocationDTO FindByCoordinates(string coords);
}
