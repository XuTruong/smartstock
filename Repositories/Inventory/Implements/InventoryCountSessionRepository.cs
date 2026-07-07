using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Inventory;
using BusinessObjects.Inventory;
using Repositories.Inventory.Interfaces;

namespace Repositories.Inventory.Implements
{
    public class InventoryCountSessionRepository : GenericRepository<InventoryCountSession>, IInventoryCountSessionRepository
    {
        public IQueryable<InventoryCountSession> GetSessionsWithDetails()
        {
            return InventoryCountSessionDAO.GetSessionsWithDetails();
        }
    }
}