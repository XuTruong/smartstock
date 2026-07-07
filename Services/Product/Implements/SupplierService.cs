using Microsoft.Extensions.Logging;
using Services.Product.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Product.Interfaces;
using BusinessObjects.Product;

namespace Services.Product.Implements
{
    public class SupplierService : GenericService<Supplier>, ISupplierService
    {
        private readonly ISupplierRepository _repository;

        public SupplierService(ISupplierRepository repository, ILogger<SupplierService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}