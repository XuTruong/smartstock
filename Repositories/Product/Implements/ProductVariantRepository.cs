using Repositories.Product.Interfaces;
using Repositories.Base.Implements;
using BusinessObjects.Product;

namespace Repositories.Product.Implements
{
    public class ProductVariantRepository : GenericRepository<ProductVariant>, IProductVariantRepository
    {
    }
}
