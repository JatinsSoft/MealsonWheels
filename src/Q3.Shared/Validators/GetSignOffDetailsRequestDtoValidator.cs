using FluentValidation;
using WC.Shared.DTO.Job;

namespace WC.Shared.Validators
{
    public class GetSignOffDetailsRequestDtoValidator : AbstractValidator<GetSignOffDetailsRequestDto>
    {
        public GetSignOffDetailsRequestDtoValidator()
        {
            RuleFor(x => x.JobId)
                .GreaterThan(0)
                .WithMessage("JobId must be greater than 0.");

            RuleFor(x => x.SectionId)
                .GreaterThan(0)
                .WithMessage("SectionId must be greater than 0.");

            RuleFor(x => x.Type)
                .NotEmpty()
                .WithMessage("Type is required.")
                .Must(type => type.Equals("Final", StringComparison.OrdinalIgnoreCase) ||
                              type.Equals("Section", StringComparison.OrdinalIgnoreCase) ||
                              type.Equals("Supplement", StringComparison.OrdinalIgnoreCase))

                .WithMessage("Type must be either 'Final' or 'Section'.");
        }
    }
}
