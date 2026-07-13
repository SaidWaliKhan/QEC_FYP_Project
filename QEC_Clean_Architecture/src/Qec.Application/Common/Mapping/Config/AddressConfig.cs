using Mapster;
using Qec.Application.Address.DTOs;

namespace Qec.Application.Common.Mapping.Config;

public class AddressConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Domain.Entities.Address, AddressDto>();
    }
}