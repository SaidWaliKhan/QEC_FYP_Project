using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAddressRepository;

namespace Qec.Application.Address.Command;
public class UpdateAddressCommandHandler(IAddressRepository addressRepository) : IRequestHandler<UpdateAddressCommand, Result<bool>>
{
    Var 
}