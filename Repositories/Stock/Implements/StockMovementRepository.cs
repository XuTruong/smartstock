using Repositories.Stock.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Stock;
using BusinessObjects.Stock;

namespace Repositories.Stock.Implements
{
    public class StockMovementRepository : GenericRepository<StockMovement>, IStockMovementRepository
    {
        // Inherits GetAll, GetById, Add, Update, Delete which call GenericDAO<T>.Instance
        // To use specific DAO methods, you can call StockMovementDAO.Instance
    }
}