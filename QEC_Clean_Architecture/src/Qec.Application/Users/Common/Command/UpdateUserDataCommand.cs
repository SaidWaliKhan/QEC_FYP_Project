using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.Users.Common.Command;
public record UpdateUserDataCommand(int OrganizationId, int UserId, UpdateUserDataDto UpdateInformationDto) : IRequest<Result<bool>>;