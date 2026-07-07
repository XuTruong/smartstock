using Microsoft.Extensions.Logging;
using Services.Product.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Product.Interfaces;
using BusinessObjects.Product;

namespace Services.Product.Implements
{
    public class UnitService : GenericService<Unit>, IUnitService
    {
        private readonly IUnitRepository _repository;

        public UnitService(IUnitRepository repository, ILogger<UnitService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}