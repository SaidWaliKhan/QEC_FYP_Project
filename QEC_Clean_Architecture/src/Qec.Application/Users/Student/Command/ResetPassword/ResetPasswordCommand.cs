using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Student.DTOs;
namespace Qec.Application.Users.Student.Command.Resetpassword;
public record ResetPasswordCommand(
 ResetPasswordDto Dto
) : IRequest<Result<bool>>;