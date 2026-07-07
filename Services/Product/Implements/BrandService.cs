using Microsoft.Extensions.Logging;
using Services.Product.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Product.Interfaces;
using BusinessObjects.Product;

namespace Services.Product.Implements
{
    public class BrandService : GenericService<Brand>, IBrandService
    {
        private readonly IBrandRepository _repository;

        public BrandService(IBrandRepository repository, ILogger<BrandService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}