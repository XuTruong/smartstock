using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Stock;

namespace Repositories.Stock.Interfaces
{
    public interface IStockMovementRepository : IGenericRepository<StockMovement>
    {
    }
}