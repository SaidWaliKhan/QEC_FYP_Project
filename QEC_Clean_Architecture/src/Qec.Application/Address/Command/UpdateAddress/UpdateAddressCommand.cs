using MediatR;
using Qec.Application.Address.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Address.Command;

public record UpdateAddressCommand(UpdateAddressDto Dto) : IRequest<Result<bool>>;