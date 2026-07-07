using Microsoft.Extensions.Logging;
using Services.Product.Interfaces;
using System.Linq;
using Services.Base.Implements;
using Repositories.Product.Interfaces;
using BusinessObjects.Product;

namespace Services.Product.Implements
{
    public class ProductVariantService : GenericService<ProductVariant>, IProductVariantService
    {
        private readonly IProductVariantRepository _productVariantRepository;

        public ProductVariantService(IProductVariantRepository repository, ILogger<ProductVariantService> logger) : base(repository, logger)
        {
            _productVariantRepository = repository;
        }

        public IQueryable<ProductVariant> GetVariantsByProductId(int productId)
        {
            return _productVariantRepository.GetAll().Where(v => v.ProductID == productId);
        }

        public bool IsSKUUnique(string sku, int? excludeVariantId = null)
        {
            if (string.IsNullOrWhiteSpace(sku)) return true;
            sku = sku.Trim();
            var query = _productVariantRepository.GetAll();
            if (excludeVariantId.HasValue)
            {
                query = query.Where(v => v.VariantID != excludeVariantId.Value);
            }
            return !query.Any(v => v.SKU.ToLower() == sku.ToLower());
        }

        public bool IsBarcodeUnique(string barcode, int? excludeVariantId = null)
        {
            if (string.IsNullOrWhiteSpace(barcode)) return true;
            barcode = barcode.Trim();
            var query = _productVariantRepository.GetAll();
            if (excludeVariantId.HasValue)
            {
                query = query.Where(v => v.VariantID != excludeVariantId.Value);
            }
            return !query.Any(v => v.Barcode.ToLower() == barcode.ToLower());
        }
    }
}
