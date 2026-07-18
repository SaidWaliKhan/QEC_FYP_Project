using Mapster;
using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.StaffModel;
using QecWebApp.UI.Models.StudentModel;

namespace QecWebApp.UI.ModelMapping.AuthConfig;

public class AuthConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateAccountModel, StudentCreateAccountRequest>();
        config.NewConfig<LoginAccountModel, StudentLoginRequest>();
        config.NewConfig<LoginStaffModel, StaffLoginRequest>();
        config.NewConfig<ForgetPasswordModel, ForgetPasswordRequest>();
        config.NewConfig<ResetPasswordModel, ResetPasswordRequest>();
        config.NewConfig<VerifyOTPModel, VerifyOTPRequest>();
    }
}