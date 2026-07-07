using Repositories.Warehouse.Interfaces;
using System.Collections.Generic;
using System.Linq;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Warehouse;
using BusinessObjects.Warehouse;

namespace Repositories.Warehouse.Implements
{
    public class StorageLocationRepository : GenericRepository<StorageLocation>, IStorageLocationRepository
    {
        public IQueryable<StorageLocation> GetStorageLocationsWithDetails()
        {
            return StorageLocationDAO.GetStorageLocationsWithDetails();
        }
    }
}