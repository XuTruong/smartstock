using Repositories.Product.Interfaces;
using System.Linq;
using System.Collections.Generic;
using Repositories.Base.Interfaces;
using Repositories.Base.Implements;
using DataAccessLayer.Product;

namespace Repositories.Product.Implements
{
    public class ProductRepository : GenericRepository<BusinessObjects.Product.Product>, IProductRepository
    {
        public IQueryable<BusinessObjects.Product.Product> GetProductsWithDetails()
        {
            return ProductDAO.GetProductsWithDetails();
        }
    }
}