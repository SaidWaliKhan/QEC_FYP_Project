using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;

namespace Qec.Application.Users.Common.Command;
public record UpdateUserDataCommand(int OrganizationId, int UserId, UpdateUserDataDto UpdateInformationDto) : IRequest<Result<bool>>;