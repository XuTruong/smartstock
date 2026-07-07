using FluentValidation;
using SmartStockWebAPI.DTOs.Issue;
using SmartStockWebAPI.Common.Constants;

namespace SmartStockWebAPI.Validators
{
    public class GoodsIssueCreateValidator : AbstractValidator<GoodsIssueCreateDTO>
    {
        public GoodsIssueCreateValidator()
        {
            RuleFor(x => x.ReceiverName)
                .NotEmpty().WithMessage(ValidationMessages.ISSUE_RECEIVER_REQUIRED);
                
            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage(ValidationMessages.ISSUE_REASON_REQUIRED);

            RuleFor(x => x.Details)
                .NotEmpty().WithMessage(ValidationMessages.ISSUE_DETAIL_REQUIRED)
                .Must(x => x != null && x.Count > 0).WithMessage(ValidationMessages.ISSUE_DETAIL_REQUIRED);

            RuleForEach(x => x.Details).SetValidator(new GoodsIssueDetailCreateValidator());
        }
    }

    public class GoodsIssueDetailCreateValidator : AbstractValidator<GoodsIssueDetailCreateDTO>
    {
        public GoodsIssueDetailCreateValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage(ValidationMessages.ISSUE_PRODUCT_INVALID);

            RuleFor(x => x.LocationId)
                .GreaterThan(0).WithMessage(ValidationMessages.ISSUE_LOCATION_INVALID);

            RuleFor(x => x.UnitId)
                .GreaterThan(0).WithMessage(ValidationMessages.ISSUE_UNIT_INVALID);

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage(ValidationMessages.ISSUE_QTY_INVALID);
        }
    }
}
