using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Adjustment;

namespace Repositories.Adjustment.Interfaces
{
    public interface IStockAdjustmentRepository : IGenericRepository<StockAdjustment>
    {
    }
}