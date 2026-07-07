using System.Linq;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;

namespace Services.Product.Interfaces
{
    public interface IProductService : IGenericService<BusinessObjects.Product.Product>
    {
        IQueryable<BusinessObjects.Product.Product> GetProductsWithDetails();
        void AddProductWithValidation(BusinessObjects.Product.Product product);
    }
}