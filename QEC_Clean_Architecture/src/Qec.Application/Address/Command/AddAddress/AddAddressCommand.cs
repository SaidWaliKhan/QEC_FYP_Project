using MediatR;
using Qec.Application.Address.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Address.Command.AddAddress;

public record AddAddressCommand(AddressDto Dto) : IRequest<Result<bool>>;