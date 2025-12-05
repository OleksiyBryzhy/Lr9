using Catalog.DAL.Repositories.Impl;
using Catalog.DAL.Repositories.Interfaces;
using Catalog.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
namespace Catalog.DAL.EF
{
    public class EFEmergencyUnitOfWork : IUnitOfWork
    {
        private EmergencyContext db;
        private EmergencyEventRepository eventRepo;
        private LocationRepository locationRepo;
        public EFEmergencyUnitOfWork(DbContextOptions options)
        {
            db = new EmergencyContext(options);
        }
        public IEmergencyEventRepository EmergencyEvents
        {
            get
            {
                if (eventRepo == null) eventRepo = new EmergencyEventRepository(db);
                return eventRepo;
            }
        }
        public ILocationRepository Locations
        {
            get
            {
                if (locationRepo == null) locationRepo = new LocationRepository(db);
                return locationRepo;
            }
        }
        public void Save() => db.SaveChanges();
        public void Dispose() { db.Dispose(); }
    }
}