using Microsoft.Extensions.Logging;
using Services.Stock.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Stock.Interfaces;
using BusinessObjects.Stock;

namespace Services.Stock.Implements
{
    public class StockBalanceService : GenericService<StockBalance>, IStockBalanceService
    {
        private readonly IStockBalanceRepository _repository;

        public StockBalanceService(IStockBalanceRepository repository, ILogger<StockBalanceService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}