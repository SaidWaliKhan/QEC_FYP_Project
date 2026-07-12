using FluentValidation;
using Qec.Application.Document.Command.SubmitDocument;
using Qec.Application.Document.Query.CheckDocument;

namespace Qec.Application.Document.Validators;

public class DocumentSubmitCommandValidator : AbstractValidator<CheckDocumentQuery>
{
    public DocumentSubmitCommandValidator()
    {
        RuleFor(x => x.OrganizationId)
            .GreaterThan(0)
            .WithMessage("OrganizationId must be greater than 0");

        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("UserId must be greater than 0");

        RuleFor(x => x.Dto)
            .SetValidator(new DocumentSubmitDtoValidator());
    }
}