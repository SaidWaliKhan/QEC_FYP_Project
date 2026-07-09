using MediatR;
using Qec.Application.Address.DTO;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAddressRepository;

namespace Qec.Application.Address.Query;

public class GetAddressByIdeQueryHandler(IAddressRepository addressRepository) : IRequestHandler<Result<AddressResponseDto>>
{
    
}