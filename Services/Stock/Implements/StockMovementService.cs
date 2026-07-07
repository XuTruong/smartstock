using Microsoft.Extensions.Logging;
using Services.Stock.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Stock.Interfaces;
using BusinessObjects.Stock;

namespace Services.Stock.Implements
{
    public class StockMovementService : GenericService<StockMovement>, IStockMovementService
    {
        private readonly IStockMovementRepository _repository;

        public StockMovementService(IStockMovementRepository repository, ILogger<StockMovementService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}