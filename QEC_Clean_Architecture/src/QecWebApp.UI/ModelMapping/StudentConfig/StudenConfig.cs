using Mapster;
using Qec.Contract.ClassRequest.DTOs;
using QecWebApp.UI.Models.ClassModel;

namespace QecWebApp.UI.ModelMapping.StudenConfig;

public class StudenConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {

        config.NewConfig<ClassResponseModel, RequestForClassRequest>();
    }
}