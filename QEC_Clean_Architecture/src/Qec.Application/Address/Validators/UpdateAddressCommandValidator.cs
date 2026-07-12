using FluentValidation;
using Qec.Application.Address.Command;

namespace Qec.Application.Address.Validators;

public class UpdateAddressCommandValidator : AbstractValidator<UpdateAddressCommand>
{
    public UpdateAddressCommandValidator()
    {
        RuleFor(x => x.Dto)
        .SetValidator(new UpdateAddressValidator());
    }
}