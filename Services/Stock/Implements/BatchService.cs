using Microsoft.Extensions.Logging;
using Services.Stock.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Stock.Interfaces;
using BusinessObjects.Stock;

namespace Services.Stock.Implements
{
    public class BatchService : GenericService<Batch>, IBatchService
    {
        private readonly IBatchRepository _repository;

        public BatchService(IBatchRepository repository, ILogger<BatchService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}