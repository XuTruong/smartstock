using Microsoft.Extensions.Logging;
using Services.Product.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Product.Interfaces;
using BusinessObjects.Product;

namespace Services.Product.Implements
{
    public class ProductUnitService : GenericService<ProductUnit>, IProductUnitService
    {
        private readonly IProductUnitRepository _repository;

        public ProductUnitService(IProductUnitRepository repository, ILogger<ProductUnitService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}