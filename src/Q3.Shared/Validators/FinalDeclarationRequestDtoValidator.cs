using FluentValidation;
using WC.Shared.DTO.Job;

namespace WC.Shared.Validators
{
    public class FinalDeclarationRequestDtoValidator : AbstractValidator<FinalDeclarationRequestDto>
    {
        public FinalDeclarationRequestDtoValidator()
        {
            RuleFor(x => x.JobId)
                .GreaterThan(0).WithMessage("JobId must be greater than 0.");

            RuleFor(x => x.FinalDeliverableDate)
                .GreaterThanOrEqualTo(x => x.DraftDeliverableDate ?? DateTime.MinValue)
                .When(x => x.FinalDeliverableDate.HasValue)
                .WithMessage("FinalDeliverableDate must be greater than or equal to DraftDeliverableDate if provided.");
        }
    }
}
