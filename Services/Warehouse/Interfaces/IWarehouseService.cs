using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Warehouse;

namespace Services.Warehouse.Interfaces
{
    public interface IWarehouseService : IGenericService<BusinessObjects.Warehouse.Warehouse>
    {
    }
}