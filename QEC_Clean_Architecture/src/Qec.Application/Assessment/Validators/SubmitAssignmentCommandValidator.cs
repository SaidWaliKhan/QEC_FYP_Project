using FluentValidation;
using Qec.Application.Assessment.Command.SubmitAssignment;

namespace Qec.Application.Assessment.Validators;
public class SubmitAssignmentCommandValidator : AbstractValidator<SubmitAssignmentCommand>
{
    public SubmitAssignmentCommandValidator()
    {
        RuleFor(x => x.Dto).SetValidator(new SubmitAssignmentDtoValidator());
    }
}