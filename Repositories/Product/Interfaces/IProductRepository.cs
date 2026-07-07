using System.Linq;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;

namespace Repositories.Product.Interfaces
{
    public interface IProductRepository : IGenericRepository<BusinessObjects.Product.Product>
    {
        IQueryable<BusinessObjects.Product.Product> GetProductsWithDetails();
    }
}