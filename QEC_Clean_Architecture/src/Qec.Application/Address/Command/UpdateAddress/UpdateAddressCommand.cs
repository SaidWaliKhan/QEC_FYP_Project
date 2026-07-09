using MediatR;
using Qec.Application.Address.DTO;
using Qec.Application.Common.Result;

namespace Qec.Application.Address.Command;

public record UpdateAddressCommand(UpdateAddressDto Dto) : IRequest<Result<bool>>;