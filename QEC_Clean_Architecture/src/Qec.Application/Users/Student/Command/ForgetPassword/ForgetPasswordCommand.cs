using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.Users.Student.Command.Forgetpassword;
public record ForgetPasswordCommand(int OrganizationId, string Email) : IRequest<Result<bool>>;