using FluentValidation;
using Qec.Application.Users.Student.Command.VerifyOTPCommand;
namespace Qec.Application.Users.Student.Validators;
public class VerifyOtpCommandValidator : AbstractValidator<VerifyOTPCommand>
{
    public VerifyOtpCommandValidator()
    {
        RuleFor(x => x.Dto).SetValidator(new VerifyOtpValidator());
    }
}