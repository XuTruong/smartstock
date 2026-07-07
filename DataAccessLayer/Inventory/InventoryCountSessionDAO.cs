using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Base;
using BusinessObjects.Inventory;

namespace DataAccessLayer.Inventory
{
    public class InventoryCountSessionDAO : GenericDAO<InventoryCountSession>
    {
        public static IQueryable<InventoryCountSession> GetSessionsWithDetails()
        {
            using var db = new SmartStockContext();
            return db.InventoryCountSessions
                .Include(s => s.Warehouse)
                .Include(s => s.CreatedByUser)
                .Include(s => s.UpdatedByUser)
                .Include(s => s.PostedByUser)
                .Include(s => s.Details)
                    .ThenInclude(d => d.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                .Include(s => s.Details)
                    .ThenInclude(d => d.StorageLocation)
                .Include(s => s.Details)
                    .ThenInclude(d => d.Batch)
                .Include(s => s.Details)
                    .ThenInclude(d => d.Serial)
                .Include(s => s.Details)
                    .ThenInclude(d => d.Evidences)
                .ToList().AsQueryable();
        }
    }
}
