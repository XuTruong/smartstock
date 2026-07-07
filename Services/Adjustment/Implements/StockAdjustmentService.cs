using Microsoft.Extensions.Logging;
using Services.Adjustment.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Adjustment.Interfaces;
using BusinessObjects.Adjustment;

namespace Services.Adjustment.Implements
{
    public class StockAdjustmentService : GenericService<StockAdjustment>, IStockAdjustmentService
    {
        private readonly IStockAdjustmentRepository _repository;

        public StockAdjustmentService(IStockAdjustmentRepository repository, ILogger<StockAdjustmentService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}