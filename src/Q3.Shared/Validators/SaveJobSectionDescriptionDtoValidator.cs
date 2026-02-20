using FluentValidation;

using WC.Shared.DTO.Job;

namespace WC.Shared.Validators
{
    public class SaveJobSectionDescriptionDtoValidator : AbstractValidator<SaveJobSectionDescriptionDto>
    {
        public SaveJobSectionDescriptionDtoValidator()
        { 
            RuleFor(x => x.Description).NotEmpty().WithMessage("Description must not be null, empty string or space");
        }
    }
}
