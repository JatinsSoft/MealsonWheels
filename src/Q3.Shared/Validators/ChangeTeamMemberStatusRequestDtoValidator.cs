using FluentValidation;
using WC.Shared.DTO.Team;

namespace WC.Shared.Validators
{
    public class ChangeTeamMemberStatusRequestDtoValidator : AbstractValidator<ChangeTeamMemberStatusRequestDto>
    {
        public ChangeTeamMemberStatusRequestDtoValidator()
        {
            RuleFor(x => x.JobMemberId)
                .GreaterThan(0)
                .WithMessage("JobMemberId must be greater than 0.");

            RuleFor(x => x.IsActive)
                .NotNull()
                .WithMessage("IsActive must be specified.");
        }
    }
}



