using Repositories.Adjustment.Interfaces;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Adjustment;
using BusinessObjects.Adjustment;

namespace Repositories.Adjustment.Implements
{
    public class StockAdjustmentRepository : GenericRepository<StockAdjustment>, IStockAdjustmentRepository
    {
        // Inherits GetAll, GetById, Add, Update, Delete which call GenericDAO<T>.Instance
        // To use specific DAO methods, you can call StockAdjustmentDAO.Instance
    }
}