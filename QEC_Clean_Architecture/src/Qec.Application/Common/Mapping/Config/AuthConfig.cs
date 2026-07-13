using Mapster;
using Qec.Application.Users.Student.DTOs;
using Qec.Domain.Entities;

namespace Qec.Application.Common.Mapping.Config;
public class AuthConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<User, ForgetPasswordResponseDto>();
    }
}