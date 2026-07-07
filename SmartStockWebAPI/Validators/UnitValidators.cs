using FluentValidation;
using SmartStockWebAPI.DTOs.Product;
using Services.Product.Interfaces;
using System.Linq;

namespace SmartStockWebAPI.Validators
{
    public class UnitCreateValidator : AbstractValidator<UnitCreateDTO>
    {
        public UnitCreateValidator(IUnitService unitService)
        {
            RuleFor(x => x.UnitName)
                .NotEmpty().WithMessage("Tên đơn vị tính không được để trống")
                .Length(1, 100).WithMessage("Tên đơn vị tính từ 1 đến 100 ký tự")
                .Must(name => !unitService.GetAll().Any(u => u.UnitName.ToLower() == name.ToLower().Trim()))
                .WithMessage("Tên đơn vị tính đã tồn tại trong hệ thống");

            RuleFor(x => x.Symbol)
                .NotEmpty().WithMessage("Ký hiệu đơn vị tính không được để trống")
                .Length(1, 50).WithMessage("Ký hiệu đơn vị tính từ 1 đến 50 ký tự")
                .Must(symbol => !unitService.GetAll().Any(u => u.Symbol.ToLower() == symbol.ToLower().Trim()))
                .WithMessage("Ký hiệu đơn vị tính đã tồn tại trong hệ thống");
        }
    }

    public class UnitUpdateValidator : AbstractValidator<(int Id, UnitUpdateDTO DTO)>
    {
        public UnitUpdateValidator(IUnitService unitService)
        {
            RuleFor(x => x.DTO.UnitName)
                .NotEmpty().WithMessage("Tên đơn vị tính không được để trống")
                .Length(1, 100).WithMessage("Tên đơn vị tính từ 1 đến 100 ký tự")
                .Must((parent, name) => !unitService.GetAll().Any(u => u.UnitID != parent.Id && u.UnitName.ToLower() == name.ToLower().Trim()))
                .WithMessage("Tên đơn vị tính đã tồn tại trong hệ thống");

            RuleFor(x => x.DTO.Symbol)
                .NotEmpty().WithMessage("Ký hiệu đơn vị tính không được để trống")
                .Length(1, 50).WithMessage("Ký hiệu đơn vị tính từ 1 đến 50 ký tự")
                .Must((parent, symbol) => !unitService.GetAll().Any(u => u.UnitID != parent.Id && u.Symbol.ToLower() == symbol.ToLower().Trim()))
                .WithMessage("Ký hiệu đơn vị tính đã tồn tại trong hệ thống");
        }
    }

    public class ProductUnitCreateValidator : AbstractValidator<ProductUnitCreateDTO>
    {
        public ProductUnitCreateValidator(IProductUnitService productUnitService, IProductVariantService variantService)
        {
            RuleFor(x => x.VariantID)
                .GreaterThan(0).WithMessage("Mã biến thể không hợp lệ");

            RuleFor(x => x.UnitID)
                .GreaterThan(0).WithMessage("Mã đơn vị tính không hợp lệ");

            RuleFor(x => x.ConversionFactor)
                .GreaterThan(0).WithMessage("Hệ số quy đổi phải lớn hơn 0");

            // Duplicate Unit assignments for the same Variant are not allowed.
            RuleFor(x => x)
                .Must(dto => !productUnitService.GetAll().Any(pu => pu.VariantID == dto.VariantID && pu.UnitID == dto.UnitID))
                .WithMessage("Đơn vị quy đổi này đã được thiết lập cho biến thể này");

            // Base Unit conversion factor validation (calculated against product base unit)
            RuleFor(x => x)
                .Must(dto => {
                    var variant = variantService.GetById(dto.VariantID);
                    if (variant == null) return true;
                    using var db = new DataAccessLayer.SmartStockContext();
                    var product = db.Products.FirstOrDefault(p => p.ProductID == variant.ProductID);
                    if (product == null) return true;
                    // If target unit is product base unit, factor must be 1
                    if (product.BaseUnitID == dto.UnitID && dto.ConversionFactor != 1m)
                    {
                        return false;
                    }
                    return true;
                })
                .WithMessage("Đơn vị tính cơ bản luôn phải có hệ số quy đổi bằng 1");
        }
    }

    public class ProductUnitUpdateValidator : AbstractValidator<ProductUnitUpdateDTO>
    {
        public ProductUnitUpdateValidator()
        {
            RuleFor(x => x.ConversionFactor)
                .GreaterThan(0).WithMessage("Hệ số quy đổi phải lớn hơn 0");
        }
    }
}
