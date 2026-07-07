using System.Collections.Generic;
using System.Linq;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Warehouse;

namespace Repositories.Warehouse.Interfaces
{
    public interface IStorageLocationRepository : IGenericRepository<StorageLocation>
    {
        IQueryable<StorageLocation> GetStorageLocationsWithDetails();
    }
}