using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Student.DTOs;

namespace Qec.Application.Users.Student.Query.VerifyOTP;
public record VerifyOTPQuery(VerifyOTPDto Dto) : IRequest<Result<ForgetPasswordResponseDto>>;