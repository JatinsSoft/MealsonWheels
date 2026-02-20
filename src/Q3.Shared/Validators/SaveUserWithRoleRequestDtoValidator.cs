using FluentValidation;
using WC.Shared.CommonHelper;
using WC.Shared.DTO.Admin;

namespace WC.Shared.Validators
{
    public class SaveUserWithRoleRequestDtoValidator : AbstractValidator<SaveUserWithRoleRequestDto>
    {
        public SaveUserWithRoleRequestDtoValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage(AppConstants.Admin.UserIdRequired);

            RuleFor(x => x.RoleId)
                .GreaterThan(0).WithMessage(AppConstants.Admin.RoleIsRequired);
        }
    }
}
