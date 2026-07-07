using Repositories.Warehouse.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Warehouse;

namespace Repositories.Warehouse.Implements
{
    public class WarehouseRepository : GenericRepository<BusinessObjects.Warehouse.Warehouse>, IWarehouseRepository
    {
        // Inherits GetAll, GetById, Add, Update, Delete which call GenericDAO<T>.Instance
        // To use specific DAO methods, you can call WarehouseDAO.Instance
    }
}