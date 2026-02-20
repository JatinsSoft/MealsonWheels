using FluentValidation;

using WC.Shared.DTO.Files;

namespace WC.Shared.Validators
{
    public class UploadFilesRequestDtoValidator : AbstractValidator<UploadFilesRequestDto>
    {
        public UploadFilesRequestDtoValidator() 
        {
            RuleFor(x => x.Files).NotEmpty().WithMessage("File collection for upload should not be empty.");
        }
    }
}
