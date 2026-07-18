using Mapster;
using Qec.Application.Users.Common.DTOs;
using Qec.Contract.User.DTOs;
namespace Qec.WebApi.Mapper.UserMappingConfig;

public class UserConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<UpdateUserDataRequest, UpdateUserDataDto>();
    }
}