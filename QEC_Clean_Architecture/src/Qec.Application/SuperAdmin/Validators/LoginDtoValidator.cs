using FluentValidation;
using Qec.Application.SuperAdmin.Query.LoginQuery;
namespace Qec.Application.SuperAdmin.Vaidators;
public class LoginDtoValidator : AbstractValidator<SuperAdminLoginQuery>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Dto.Email)
                .NotEmpty()
                .EmailAddress().WithMessage("A valid email address is required.").OverridePropertyName("Email");

        RuleFor(x => x.Dto.Password)
                .NotEmpty()
                .WithMessage("A valid email address is required.");

    }
}