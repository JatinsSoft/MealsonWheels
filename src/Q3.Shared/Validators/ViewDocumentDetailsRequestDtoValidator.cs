using FluentValidation;
using WC.Shared.DTO.Job;

namespace WC.Shared.Validators
{
    public class ViewDocumentDetailsRequestDtoValidator : AbstractValidator<ViewDocumentDetailsRequestDto>
    {
        public ViewDocumentDetailsRequestDtoValidator()
        {
            RuleFor(x => x.JobId)
                .GreaterThan(0)
                .WithMessage("JobId must be greater than 0.");

            RuleFor(x => x.SectionId)
                .GreaterThan(0)
                .WithMessage("SectionId must be greater than 0.");

            RuleFor(x => x.SubsectionId)
                .GreaterThan(0)
                .When(x => x.SubsectionId.HasValue)
                .WithMessage("SubsectionId, if provided, must be greater than 0.");
        }
    }
}


