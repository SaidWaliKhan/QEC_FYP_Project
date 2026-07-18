using Mapster;
using Qec.Contract.SuperAdmin.DTOs;
using QecWebApp.UI.Models.SuperAdminModel;

namespace QecWebApp.UI.ModelMapping.SuperAdminConfig;
public class SuperAdminConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<SuperAdminLoginModel, SuperAdminLoginRequest>();
    }
}