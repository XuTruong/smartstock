using FluentValidation;
using SmartStockWebAPI.DTOs.Auth;
using SmartStockWebAPI.Common.Constants;

namespace SmartStockWebAPI.Validators
{
    public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequestDTO>
    {
        public UpdateProfileRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage(ValidationMessages.PROFILE_FULLNAME_REQUIRED);

            RuleFor(x => x.Phone)
                .Matches(@"^\d{10}$").WithMessage(ValidationMessages.PROFILE_PHONE_FORMAT)
                .When(x => !string.IsNullOrEmpty(x.Phone));
        }
    }

    public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequestDTO>
    {
        public ChangePasswordRequestValidator()
        {
            RuleFor(x => x.OldPassword)
                .NotEmpty().WithMessage(ValidationMessages.PROFILE_OLDPASSWORD_REQUIRED);

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage(ValidationMessages.PROFILE_NEWPASSWORD_REQUIRED)
                .MinimumLength(8).WithMessage(ValidationMessages.PROFILE_NEWPASSWORD_MINLENGTH)
                .Matches(@"[A-Z]").WithMessage(ValidationMessages.PROFILE_PASSWORD_UPPERCASE)
                .Matches(@"[a-z]").WithMessage(ValidationMessages.PROFILE_PASSWORD_LOWERCASE)
                .Matches(@"[0-9]").WithMessage(ValidationMessages.PROFILE_PASSWORD_NUMBER)
                .Matches(@"[^a-zA-Z0-9]").WithMessage(ValidationMessages.PROFILE_PASSWORD_SPECIAL);
        }
    }
}
