using Mapster;
using Qec.Application.Address.DTO;

namespace Qec.Application.Common.Mapping.Config;

public class AssessmentConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Domain.Entities.Address, AddressDto>();
    }
}