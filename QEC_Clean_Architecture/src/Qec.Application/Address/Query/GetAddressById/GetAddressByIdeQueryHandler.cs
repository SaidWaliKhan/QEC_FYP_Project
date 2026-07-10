using MapsterMapper;
using MediatR;
using Qec.Application.Address.DTOs;
using Qec.Application.Common.Interface.ICacheService;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAddressRepository;

namespace Qec.Application.Address.Query.GetAddressById;

public class GetAddressByIdQueryHandler(IAddressRepository addressRepository, IMapper mapper, ICacheService cacheService) : IRequestHandler<GetAddressByIdQuery, Result<AddressResponseDto>>
{
    public async Task<Result<AddressResponseDto>> Handle(GetAddressByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.OrganizationId <= 0)
        {
            return Result<AddressResponseDto>.Error("Invalid Parameters");
        }
        var cacheKey = $"organization:{request.OrganizationId}:address";


        var address = await cacheService.GetAsync<Qec.Domain.Entities.Address>(cacheKey, () => addressRepository.GetAddressByOrgId(request.OrganizationId), cancellationToken);
        if (address == null)
        {
            return Result<AddressResponseDto>.Error("No address exist with this Id");
        }
        return Result<AddressResponseDto>.Ok(mapper.Map<AddressResponseDto>(address));
    }
}