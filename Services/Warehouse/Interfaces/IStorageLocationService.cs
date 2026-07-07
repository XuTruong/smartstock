using System.Collections.Generic;
using System.Linq;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Warehouse;

namespace Services.Warehouse.Interfaces
{
    public interface IStorageLocationService : IGenericService<StorageLocation>
    {
        IQueryable<StorageLocation> GetStorageLocationsWithDetails();
    }
}