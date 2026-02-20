using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using WC.Shared.DTO.Job;

namespace WC.Shared.Validators
{
    public class CommentDtoValidator : AbstractValidator<CommentDto>
    {
        public  CommentDtoValidator()
        {
            RuleFor(x => x.CommentText)
                .NotEmpty()
                .WithMessage("CommentText must not be empty.")
                .Must(text => !string.IsNullOrWhiteSpace(text))
                .WithMessage("CommentText cannot be only spaces.")
                .MaximumLength(1000)
                .WithMessage("CommentText cannot exceed 1000 characters.");

            RuleFor(x => x.JobId)
               .GreaterThan(0)
               .WithMessage("JobId must be greater than 0 and cannot be null.");

            RuleFor(x => x.SectionId)
                .GreaterThan(0)
                .WithMessage("SectionId must be greater than 0 and cannot be null.");

           
        }
    }
}
