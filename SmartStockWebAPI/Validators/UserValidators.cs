using FluentValidation;
using SmartStockWebAPI.DTOs.Identity;
using SmartStockWebAPI.Common.Constants;

namespace SmartStockWebAPI.Validators
{
    public class UserCreateValidator : AbstractValidator<UserCreateDTO>
    {
        public UserCreateValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(ValidationMessages.PROFILE_FULLNAME_REQUIRED);

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(ValidationMessages.USER_EMAIL_REQUIRED)
                .Matches(@"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$").WithMessage(ValidationMessages.USER_EMAIL_INVALID);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage(ValidationMessages.USER_PASSWORD_REQUIRED)
                .MinimumLength(8).WithMessage(ValidationMessages.PROFILE_NEWPASSWORD_MINLENGTH)
                .Matches("[A-Z]").WithMessage(ValidationMessages.PROFILE_PASSWORD_UPPERCASE)
                .Matches("[a-z]").WithMessage(ValidationMessages.PROFILE_PASSWORD_LOWERCASE)
                .Matches("[0-9]").WithMessage(ValidationMessages.PROFILE_PASSWORD_NUMBER)
                .Matches("[^a-zA-Z0-9]").WithMessage(ValidationMessages.PROFILE_PASSWORD_SPECIAL);

            RuleFor(x => x.Phone)
                .Matches(@"^\d{10}$").WithMessage(ValidationMessages.PROFILE_PHONE_FORMAT)
                .When(x => !string.IsNullOrEmpty(x.Phone));

            RuleFor(x => x.RoleId)
                .GreaterThan(0).WithMessage(ValidationMessages.USER_ROLE_REQUIRED);
        }
    }

    public class UserUpdateValidator : AbstractValidator<UserUpdateDTO>
    {
        public UserUpdateValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(ValidationMessages.PROFILE_FULLNAME_REQUIRED);

            RuleFor(x => x.Phone)
                .Matches(@"^\d{10}$").WithMessage(ValidationMessages.PROFILE_PHONE_FORMAT)
                .When(x => !string.IsNullOrEmpty(x.Phone));

            RuleFor(x => x.RoleId)
                .GreaterThan(0).WithMessage(ValidationMessages.USER_ROLE_REQUIRED);
                
            RuleFor(x => x.Status)
                .Must(x => x == 1 || x == 2).WithMessage("Trạng thái không hợp lệ.");
        }
    }
}
