using Mapster;
using Qec.Application.Address.Command;
using Qec.Application.Address.Command.AddAddress;
using Qec.Contract.Address.DTOs;

namespace Qec.WebApi.Mapper.AddressMappingConfig;

public class AddressConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<AddressRequest, AddAddressCommand>()
        .Map(des => des.Dto, src => src);
        config.NewConfig<UpdateAddressRequest, UpdateAddressCommand>()
        .Map(des => des.Dto, src => src);
    }
}