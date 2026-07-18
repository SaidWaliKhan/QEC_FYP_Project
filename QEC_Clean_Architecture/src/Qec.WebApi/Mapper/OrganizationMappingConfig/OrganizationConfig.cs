using Mapster;
using Qec.Application.Organization.Command.CreateOrganization;
using Qec.Contract.Organization.DTOs;

namespace Qec.WebApi.Common.Mapper.OrganizationMappingConfig;

public class OrganizationConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateOrganizationRequest, CreateOrganizationCommand>()
          .Map(des => des.Dto, src => src);
    }
}