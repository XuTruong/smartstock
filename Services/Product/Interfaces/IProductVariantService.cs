using Services.Base.Interfaces;
using BusinessObjects.Product;
using System.Linq;

namespace Services.Product.Interfaces
{
    public interface IProductVariantService : IGenericService<ProductVariant>
    {
        IQueryable<ProductVariant> GetVariantsByProductId(int productId);
        bool IsSKUUnique(string sku, int? excludeVariantId = null);
        bool IsBarcodeUnique(string barcode, int? excludeVariantId = null);
    }
}
