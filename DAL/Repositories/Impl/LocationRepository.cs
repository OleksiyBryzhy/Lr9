using Catalog.DAL.Entities;
using Catalog.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Catalog.DAL.Repositories.Impl
{
    public class LocationRepository : BaseRepository<Location>, ILocationRepository
    {
        internal LocationRepository(DbContext ctx) : base(ctx) { }

        public IEnumerable<Location> FindByCity(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return new List<Location>();

            return _set
                .Where(l => l.City.ToLower() == city.ToLower())
                .ToList();
        }

        public Location FindByCoordinates(string coords)
        {
            if (string.IsNullOrWhiteSpace(coords))
                return null;

            return _set
                .FirstOrDefault(l => l.Coordinates == coords);
        }
    }
}
