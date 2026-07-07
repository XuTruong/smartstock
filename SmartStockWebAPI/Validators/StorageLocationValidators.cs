using FluentValidation;
using SmartStockWebAPI.DTOs.Warehouse;
using BusinessObjects.Warehouse.Enums;
using Services.Warehouse.Interfaces;
using System.Linq;

namespace SmartStockWebAPI.Validators
{
    public class StorageLocationCreateValidator : AbstractValidator<StorageLocationCreateDTO>
    {
        public StorageLocationCreateValidator(IStorageLocationService service, IWarehouseService warehouseService)
        {
            RuleFor(x => x.WarehouseID)
                .GreaterThan(0).WithMessage("Kho hàng không hợp lệ")
                .Must(wId => {
                    var wh = warehouseService.GetById(wId);
                    return wh != null && wh.Status == WarehouseStatus.ACTIVE;
                }).WithMessage("Kho hàng phải đang hoạt động (ACTIVE)");

            RuleFor(x => x.Zone)
                .NotEmpty().WithMessage("Zone không được để trống")
                .MaximumLength(50).WithMessage("Zone tối đa 50 ký tự");

            RuleFor(x => x.Rack)
                .NotEmpty().WithMessage("Rack không được để trống")
                .MaximumLength(50).WithMessage("Rack tối đa 50 ký tự");

            RuleFor(x => x.Shelf)
                .NotEmpty().WithMessage("Shelf không được để trống")
                .MaximumLength(50).WithMessage("Shelf tối đa 50 ký tự");

            RuleFor(x => x.Bin)
                .NotEmpty().WithMessage("Bin không được để trống")
                .MaximumLength(50).WithMessage("Bin tối đa 50 ký tự");

            RuleFor(x => x)
                .Must(dto => {
                    var code = $"{dto.Zone?.Trim()}-{dto.Rack?.Trim()}-{dto.Shelf?.Trim()}-{dto.Bin?.Trim()}".ToUpper();
                    bool exists = service.GetAll().Any(sl => sl.WarehouseID == dto.WarehouseID && sl.LocationCode.ToUpper() == code);
                    return !exists;
                }).WithMessage("Vị trí (Zone-Rack-Shelf-Bin) này đã tồn tại trong kho này");
        }
    }

    public class StorageLocationUpdateValidator : AbstractValidator<(int Id, StorageLocationUpdateDTO DTO)>
    {
        public StorageLocationUpdateValidator(IStorageLocationService service, IWarehouseService warehouseService)
        {
            RuleFor(x => x.DTO.WarehouseID)
                .GreaterThan(0).WithMessage("Kho hàng không hợp lệ")
                .Must(wId => {
                    var wh = warehouseService.GetById(wId);
                    return wh != null && wh.Status == WarehouseStatus.ACTIVE;
                }).WithMessage("Kho hàng phải đang hoạt động (ACTIVE)");

            RuleFor(x => x.DTO.Zone)
                .NotEmpty().WithMessage("Zone không được để trống")
                .MaximumLength(50).WithMessage("Zone tối đa 50 ký tự");

            RuleFor(x => x.DTO.Rack)
                .NotEmpty().WithMessage("Rack không được để trống")
                .MaximumLength(50).WithMessage("Rack tối đa 50 ký tự");

            RuleFor(x => x.DTO.Shelf)
                .NotEmpty().WithMessage("Shelf không được để trống")
                .MaximumLength(50).WithMessage("Shelf tối đa 50 ký tự");

            RuleFor(x => x.DTO.Bin)
                .NotEmpty().WithMessage("Bin không được để trống")
                .MaximumLength(50).WithMessage("Bin tối đa 50 ký tự");

            RuleFor(x => x)
                .Must(parent => {
                    var dto = parent.DTO;
                    var code = $"{dto.Zone?.Trim()}-{dto.Rack?.Trim()}-{dto.Shelf?.Trim()}-{dto.Bin?.Trim()}".ToUpper();
                    bool exists = service.GetAll().Any(sl => sl.LocationID != parent.Id && sl.WarehouseID == dto.WarehouseID && sl.LocationCode.ToUpper() == code);
                    return !exists;
                }).WithMessage("Vị trí (Zone-Rack-Shelf-Bin) này đã tồn tại trong kho này");
        }
    }
}

