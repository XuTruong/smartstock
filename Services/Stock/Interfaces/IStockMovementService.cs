using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using BusinessObjects.Stock;

namespace Services.Stock.Interfaces
{
    public interface IStockMovementService : IGenericService<StockMovement>
    {
    }
}