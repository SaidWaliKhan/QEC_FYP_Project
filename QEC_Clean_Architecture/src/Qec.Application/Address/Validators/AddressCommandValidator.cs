using FluentValidation;
using Qec.Application.Address.Command.AddAddress;

namespace Qec.Application.Address.Validators;

public class AddressCommandValidator : AbstractValidator<AddAddressCommand>
{
    public AddressCommandValidator()
    {
        RuleFor(x => x.Dto)
        .SetValidator(new AddressDtoValidator());
    }
}