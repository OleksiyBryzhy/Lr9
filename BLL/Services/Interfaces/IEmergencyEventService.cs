using BLL.DTOs.EmergencyEvent;
using System.Collections.Generic;

namespace BLL.Services.Interfaces;

public interface IEmergencyEventService
{
    void CreateEvent(CreateEmergencyEventDTO dto);
    void UpdateEvent(int id, UpdateEmergencyEventDTO dto);
    void DeleteEvent(int id);
    IEnumerable<EmergencyEventDTO> GetAll();
    EmergencyEventDTO GetById(int id);
    IEnumerable<EmergencyEventDTO> GetActive();
    IEnumerable<EmergencyEventDTO> FindByType(string type);
    IEnumerable<EmergencyEventDTO> GetByRegion(string region);
}
