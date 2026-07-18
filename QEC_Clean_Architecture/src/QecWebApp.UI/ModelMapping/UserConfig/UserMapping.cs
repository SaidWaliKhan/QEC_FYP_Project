using Mapster;
using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.SharedModel.Classes;
using QecWebApp.UI.Models.StaffModel;

namespace QecWebApp.UI.ModelMapping.UserConfig;

public class UserMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateStaffFormModel, RegisterAcedamicPersonRequest>();
        config.NewConfig<UpdateUserDataModel, UpdateUserDataRequest>();

    }
}