using Catalog.DAL.Entities;
using Catalog.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Catalog.DAL.Repositories.Impl
{
    public class EmergencyEventRepository : BaseRepository<EmergencyEvent>, IEmergencyEventRepository
    {
        internal EmergencyEventRepository(DbContext ctx) : base(ctx) { }

        public IEnumerable<EmergencyEvent> GetActive()
        {
            return _set
                .Where(e => e.Status == "Active")
                .ToList();
        }

        public IEnumerable<EmergencyEvent> FindByType(string type)
        {
            if (string.IsNullOrWhiteSpace(type))
                return new List<EmergencyEvent>();

            return _set
                .Where(e => e.Type.ToLower() == type.ToLower())
                .ToList();
        }

        public IEnumerable<EmergencyEvent> GetByRegion(string region)
        {
            if (string.IsNullOrWhiteSpace(region))
                return new List<EmergencyEvent>();

            return _set
                .Where(e => e.Locations.Any(l => l.Region.ToLower() == region.ToLower()))
                .ToList();
        }
    }
}
