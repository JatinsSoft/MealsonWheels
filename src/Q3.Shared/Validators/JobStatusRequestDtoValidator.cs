using FluentValidation;

using WC.Shared.DTO.Erp;

namespace WC.Shared.Validators
{
    public class JobStatusRequestDtoValidator : AbstractValidator<JobStatusRequestDto>
    {
        public JobStatusRequestDtoValidator() 
        {
            RuleFor(x => x.JobId).NotEmpty().WithMessage("Job Id must not be empty.");
        }
    }
}
