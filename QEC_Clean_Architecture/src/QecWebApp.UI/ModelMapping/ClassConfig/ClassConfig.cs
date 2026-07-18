using Mapster;
using Qec.Contract.Class.DTOs;
using QecWebApp.UI.Models.ClassModel;

namespace QecWebApp.UI.ModelMapping.ClassConfg;

public class ClassConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ClassModel, ClassRequest>();
    }
}