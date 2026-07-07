using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Warehouse;

namespace Repositories.Warehouse.Interfaces
{
    public interface IWarehouseRepository : IGenericRepository<BusinessObjects.Warehouse.Warehouse>
    {
    }
}