using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Base;
using BusinessObjects.Warehouse;

namespace DataAccessLayer.Warehouse
{
    public class WarehouseDAO : GenericDAO<BusinessObjects.Warehouse.Warehouse>
    {
    }
}
