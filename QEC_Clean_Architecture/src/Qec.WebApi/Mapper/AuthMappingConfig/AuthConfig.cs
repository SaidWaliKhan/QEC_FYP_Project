using Mapster;
using Qec.Application.Users.Common.DTOs;
using Qec.Application.Users.Student.Command.Forgetpassword;
using Qec.Application.Users.Student.Command.Resetpassword;
using Qec.Application.Users.Student.Command.VerifyOTPCommand;
using Qec.Contract.User.DTOs;

namespace Qec.WebApi.Mapper.AuthMappingConfig;

public class AuthConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<AuthResponseDto, UserResponse>();
        config.NewConfig<ForgetPasswordRequest, ForgetPasswordCommand>()
        .Map(des => des, src => src);
        config.NewConfig<VerifyOTPRequest, VerifyOTPCommand>()
        .Map(des => des.Dto, src => src);
        config.NewConfig<ResetPasswordRequest, ResetPasswordCommand>()
        .Map(des => des.Dto, src => src);

    }
}