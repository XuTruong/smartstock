using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Base;
using BusinessObjects.Warehouse;

namespace DataAccessLayer.Warehouse
{
    public class StorageLocationDAO : GenericDAO<StorageLocation>
    {
        public static IQueryable<StorageLocation> GetStorageLocationsWithDetails()
        {
            var db = new SmartStockContext();
            return db.StorageLocations
                .Include(s => s.Warehouse);
        }
    }
}
