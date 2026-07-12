using FluentValidation;
using Qec.Application.Assessment.Command.McqSubmission;

namespace Qec.Application.Assessment.Validators;

public class McqSubmissionCommandValidator : AbstractValidator<McqSubmissionCommand>
{
    public McqSubmissionCommandValidator()
    {
        RuleFor(x => x.Dto)
            .SetValidator(new McqSubmissionDtoValidator());
    }
}