using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Inventory.Interfaces;
using BusinessObjects.Inventory;
using Services.Inventory.Interfaces;

namespace Services.Inventory.Implements
{
    public class InventoryCountDetailService : GenericService<InventoryCountDetail>, IInventoryCountDetailService
    {
        private readonly IInventoryCountDetailRepository _repository;

        public InventoryCountDetailService(IInventoryCountDetailRepository repository, ILogger<InventoryCountDetailService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}