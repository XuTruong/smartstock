using FluentValidation;
using SmartStockWebAPI.DTOs.Identity;
using SmartStockWebAPI.Common.Constants;

namespace SmartStockWebAPI.Validators
{
    public class RoleCreateValidator : AbstractValidator<RoleCreateDTO>
    {
        public RoleCreateValidator()
        {
            RuleFor(x => x.RoleName)
                .NotEmpty().WithMessage(ValidationMessages.ROLE_NAME_REQUIRED);
        }
    }
    
    public class RolePermissionsUpdateValidator : AbstractValidator<RolePermissionsUpdateDTO>
    {
        public RolePermissionsUpdateValidator()
        {
            RuleFor(x => x.PermissionIds)
                .NotNull().WithMessage("Danh sách quyền không được để trống.");
        }
    }
}
