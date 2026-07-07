using FluentValidation;
using SmartStockWebAPI.DTOs.Product;
using SmartStockWebAPI.DTOs.Product.Request;
using Services.Product.Interfaces;
using System.Linq;

namespace SmartStockWebAPI.Validators
{
    public class ProductCreateValidator : AbstractValidator<ProductCreateDTO>
    {
        public ProductCreateValidator(IProductService productService, IProductVariantService variantService)
        {
            RuleFor(x => x.ProductName)
                .NotEmpty().WithMessage("Tên sản phẩm là bắt buộc")
                .Length(3, 200).WithMessage("Tên sản phẩm phải từ 3 đến 200 ký tự")
                .Must(name => !productService.GetAll().Any(p => p.ProductName.ToLower() == name.ToLower().Trim()))
                .WithMessage("Tên sản phẩm đã tồn tại trong hệ thống");

            RuleFor(x => x.CategoryID)
                .GreaterThan(0).WithMessage("Sản phẩm phải thuộc về một Danh mục");

            RuleFor(x => x.BaseUnitID)
                .GreaterThan(0).WithMessage("Sản phẩm phải có một Đơn vị tính cơ bản");
        }
    }

    public class ProductUpdateValidator : AbstractValidator<(int Id, ProductUpdateDTO DTO)>
    {
        public ProductUpdateValidator(IProductService productService)
        {
            RuleFor(x => x.DTO.ProductName)
                .NotEmpty().WithMessage("Tên sản phẩm là bắt buộc")
                .Length(3, 200).WithMessage("Tên sản phẩm phải từ 3 đến 200 ký tự")
                .Must((parent, name) => !productService.GetAll().Any(p => p.ProductID != parent.Id && p.ProductName.ToLower() == name.ToLower().Trim()))
                .WithMessage("Tên sản phẩm đã tồn tại trong hệ thống");

            RuleFor(x => x.DTO.CategoryID)
                .GreaterThan(0).WithMessage("Sản phẩm phải thuộc về một Danh mục");

            RuleFor(x => x.DTO.BaseUnitID)
                .GreaterThan(0).WithMessage("Sản phẩm phải có một Đơn vị tính cơ bản");
        }
    }

    public class ProductVariantCreateValidator : AbstractValidator<ProductVariantCreateDTO>
    {
        public ProductVariantCreateValidator(IProductVariantService variantService)
        {
            RuleFor(x => x.VariantName)
                .NotEmpty().WithMessage("Tên biến thể là bắt buộc")
                .Length(1, 200).WithMessage("Tên biến thể tối đa 200 ký tự");

            RuleFor(x => x.SKU)
                .NotEmpty().WithMessage("Mã SKU là bắt buộc")
                .Must(sku => variantService.IsSKUUnique(sku))
                .WithMessage("Mã SKU đã tồn tại trên hệ thống");

            RuleFor(x => x.Barcode)
                .Must(barcode => string.IsNullOrWhiteSpace(barcode) || variantService.IsBarcodeUnique(barcode))
                .WithMessage("Mã vạch đã tồn tại trên hệ thống");

            RuleFor(x => x.CostPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Giá mua không được âm");

            RuleFor(x => x.MinimumStockLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Mức tồn tối thiểu không được âm");
        }
    }

    public class ProductVariantUpdateValidator : AbstractValidator<(int Id, ProductVariantUpdateDTO DTO)>
    {
        public ProductVariantUpdateValidator(IProductVariantService variantService)
        {
            RuleFor(x => x.DTO.VariantName)
                .NotEmpty().WithMessage("Tên biến thể là bắt buộc")
                .Length(1, 200).WithMessage("Tên biến thể tối đa 200 ký tự");

            RuleFor(x => x.DTO.SKU)
                .NotEmpty().WithMessage("Mã SKU là bắt buộc")
                .Must((parent, sku) => variantService.IsSKUUnique(sku, parent.Id))
                .WithMessage("Mã SKU đã tồn tại trên hệ thống");

            RuleFor(x => x.DTO.Barcode)
                .Must((parent, barcode) => string.IsNullOrWhiteSpace(barcode) || variantService.IsBarcodeUnique(barcode, parent.Id))
                .WithMessage("Mã vạch đã tồn tại trên hệ thống");

            RuleFor(x => x.DTO.CostPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Giá mua không được âm");

            RuleFor(x => x.DTO.MinimumStockLevel)
                .GreaterThanOrEqualTo(0).WithMessage("Mức tồn tối thiểu không được âm");
        }
    }
}
