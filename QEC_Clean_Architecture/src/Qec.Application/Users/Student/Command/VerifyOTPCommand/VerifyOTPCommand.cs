using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Student.DTOs;

namespace Qec.Application.Users.Student.Command.VerifyOTPCommand;
public record VerifyOTPCommand(VerifyOTPDto Dto) : IRequest<Result<bool>>;