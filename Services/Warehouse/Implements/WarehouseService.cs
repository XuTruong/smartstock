using Microsoft.Extensions.Logging;
using Services.Warehouse.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Warehouse.Interfaces;
using BusinessObjects.Warehouse;

namespace Services.Warehouse.Implements
{
    public class WarehouseService : GenericService<BusinessObjects.Warehouse.Warehouse>, IWarehouseService
    {
        private readonly IWarehouseRepository _repository;

        public WarehouseService(IWarehouseRepository repository, ILogger<WarehouseService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}