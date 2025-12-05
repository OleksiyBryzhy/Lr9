using Catalog.DAL.Entities;
using System.Collections.Generic;

namespace Catalog.DAL.Repositories.Interfaces
{
    public interface IEmergencyEventRepository : IRepository<EmergencyEvent>
    {
        IEnumerable<EmergencyEvent> GetActive();
        IEnumerable<EmergencyEvent> FindByType(string type);
        IEnumerable<EmergencyEvent> GetByRegion(string region);
    }
}
