using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Inventory;
using BusinessObjects.Inventory;
using Repositories.Inventory.Interfaces;

namespace Repositories.Inventory.Implements
{
    public class InventoryCountDetailRepository : GenericRepository<InventoryCountDetail>, IInventoryCountDetailRepository
    {
        // Inherits GetAll, GetById, Add, Update, Delete which call GenericDAO<T>.Instance
        // To use specific DAO methods, you can call InventoryCountDetailDAO.Instance
    }
}