using Mapster;
using Qec.Application.SuperAdmin.Query.LoginQuery;
using Qec.Contract.SuperAdmin.DTOs;

namespace Qec.WebApi.Mapper.SuperAdminMappingConfig;
public class SuperAdminConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<SuperAdminLoginRequest, SuperAdminLoginQuery>()
        .Map(des => des.Dto, src => src);
    }
}