using FluentValidation;
using WC.Shared.DTO.Team;

namespace WC.Shared.Validators
{
    public class EditTeamMemberRequestDtoValidator : AbstractValidator<EditTeamMemberRequestDto>
    {
        public EditTeamMemberRequestDtoValidator()
        {
            RuleFor(x => x.JobMemberId)
                .GreaterThan(0)
                .WithMessage("JobId must be greater than 0.");

            RuleFor(x => x.Remark)
                .MaximumLength(50)
                .WithMessage("Remark cannot exceed 50 characters.");
        }
    }
}

