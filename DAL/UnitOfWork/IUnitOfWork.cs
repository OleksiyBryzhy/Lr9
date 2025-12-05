using System;
using Catalog.DAL.Repositories.Interfaces;
namespace Catalog.DAL.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IEmergencyEventRepository EmergencyEvents { get; }
        ILocationRepository Locations { get; }
        void Save();
    }
}