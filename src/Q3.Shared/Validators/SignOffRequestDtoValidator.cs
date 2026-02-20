using FluentValidation;
using WC.Shared.DTO.Job;

namespace WC.Shared.Validators
{
    public class SignOffRequestDtoValidator : AbstractValidator<SignOffRequestDto>
    {
        public SignOffRequestDtoValidator()
        {
            RuleFor(x => x.JobId)
                .GreaterThan(0)
                .WithMessage("JobId must be greater than zero.");

            RuleFor(x => x.SectionId)
                .GreaterThan(0)
                .WithMessage("SectionId must be greater than zero.");

            RuleFor(x => x.Type)
                .NotEmpty()
                .WithMessage("Type is required.")
                .Must(type => type == "Section" || type == "Final" || type == "Supplement")
                .WithMessage("Type must be either 'Section' or 'Final' or 'Supplement'.");

        }
    }
}
