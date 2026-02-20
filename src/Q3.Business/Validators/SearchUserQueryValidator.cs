using FluentValidation;
using WC.Data.Query.Dto.Admin;
using WC.Shared.CommonHelper;

namespace WC.Business.Validators
{
    public class SearchUserRequestDtoValidator : AbstractValidator<SearchUserRequestDto>
    {
        public SearchUserRequestDtoValidator()
        {
            RuleFor(x => new { x.Name, x.Email })
                .Must(x => !string.IsNullOrWhiteSpace(x.Name) || !string.IsNullOrWhiteSpace(x.Email))
                .WithMessage(AppConstants.Admin.PleaseProvideNameorEmail);

            RuleFor(x => new { x.Name, x.Email })
                .Must(x => string.IsNullOrWhiteSpace(x.Name) || string.IsNullOrWhiteSpace(x.Email))
                .WithMessage(AppConstants.Admin.PleaseSearchNameorEmail);
        }
    }
}
