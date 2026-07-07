using Microsoft.Extensions.Logging;
using Services.Product.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Product.Interfaces;
using BusinessObjects.Product;

namespace Services.Product.Implements
{
    public class CategoryService : GenericService<Category>, ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository, ILogger<CategoryService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}