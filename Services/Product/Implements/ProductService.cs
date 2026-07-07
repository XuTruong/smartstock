using BusinessObjects.Product.Enums;
using Microsoft.Extensions.Logging;
using Services.Product.Interfaces;
using System.Linq;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Product.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;

namespace Services.Product.Implements
{
    public class ProductService : GenericService<BusinessObjects.Product.Product>, IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository, ILogger<ProductService> logger) : base(productRepository, logger)
        {
            _productRepository = productRepository;
        }

        public IQueryable<BusinessObjects.Product.Product> GetProductsWithDetails()
        {
            return _productRepository.GetProductsWithDetails();
        }

        public void AddProductWithValidation(BusinessObjects.Product.Product product)
        {
            var exists = _productRepository.GetAll().Any(p => p.ProductName == product.ProductName);
            if (exists)
            {
                throw new InvalidOperationException("Tên sản phẩm đã tồn tại trong hệ thống. Vui lòng nhập tên khác!");
            }

            _repository.Add(product);
        }

        public override void Update(BusinessObjects.Product.Product product)
        {
            var original = _productRepository.GetAll()
                .AsNoTracking()
                .FirstOrDefault(p => p.ProductID == product.ProductID);

            if (original != null && original.TrackingMethod != product.TrackingMethod)
            {
                using var db = new DataAccessLayer.SmartStockContext();
                var variantIds = db.ProductVariants
                    .Where(v => v.ProductID == product.ProductID)
                    .Select(v => v.VariantID)
                    .ToList();

                if (variantIds.Any())
                {
                    var hasMovements = db.StockMovements.Any(m => variantIds.Contains(m.VariantID));
                    var hasBalances = db.StockBalances.Any(b => variantIds.Contains(b.VariantID) && b.Quantity > 0);

                    if (hasMovements || hasBalances)
                    {
                        throw new InvalidOperationException("Không thể thay đổi phương thức theo dõi vì sản phẩm này đã phát sinh giao dịch kho!");
                    }
                }
            }

            base.Update(product);
        }
    }
}
