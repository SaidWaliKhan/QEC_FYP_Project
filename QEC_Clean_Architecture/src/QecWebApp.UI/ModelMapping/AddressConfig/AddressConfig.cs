using Mapster;
using Qec.Contract.Address.DTOs;
using QecWebApp.UI.Models.AddressModel;

namespace QecWebApp.UI.ModelMapping.AddressConfig;

public class AddressConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<AddAddressModel, AddressRequest>();
        config.NewConfig<UpdateAddressModel, UpdateAddressRequest>();

    }
}