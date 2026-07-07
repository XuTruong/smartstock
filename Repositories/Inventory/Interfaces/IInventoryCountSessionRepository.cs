using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Inventory;

namespace Repositories.Inventory.Interfaces
{
    public interface IInventoryCountSessionRepository : IGenericRepository<InventoryCountSession>
    {
        IQueryable<InventoryCountSession> GetSessionsWithDetails();
    }
}