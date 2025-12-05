using Catalog.DAL.Entities;
using System.Collections.Generic;

namespace Catalog.DAL.Repositories.Interfaces
{
    public interface ILocationRepository : IRepository<Location>
    {
        IEnumerable<Location> FindByCity(string city);
        Location FindByCoordinates(string coords);
    }
}
