using FluentValidation;
using WC.Shared.DTO.Team;

namespace WC.Shared.Validators
{
    public class AddTeamMemberRequestDtoValidator : AbstractValidator<AddTeamMemberRequestDto>
    {
        public AddTeamMemberRequestDtoValidator()
        {
            RuleFor(x => x.JobId)
                .GreaterThan(0)
                .WithMessage("JobId must be greater than 0.");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.RoleId)
                .GreaterThan(0)
                .WithMessage("RoleId must be greater than 0.");

            RuleFor(x => x.Remark)
                .MaximumLength(50)
                .WithMessage("Remark cannot exceed 50 characters.");
        }
    }
}
