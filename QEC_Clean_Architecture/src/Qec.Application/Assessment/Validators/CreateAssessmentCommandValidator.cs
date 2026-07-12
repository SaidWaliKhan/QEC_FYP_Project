using FluentValidation;
using Qec.Application.Assessment.Command.CreateAssessment;

namespace Qec.Application.Assessment.Validators;

public class CreateAssessmentCommandValidator : AbstractValidator<CreateAssessmentCommand>
{
    public CreateAssessmentCommandValidator()
    {
        RuleFor(x => x.Dto).SetValidator(new CreateAssessmentDtoValidator());
    }
}