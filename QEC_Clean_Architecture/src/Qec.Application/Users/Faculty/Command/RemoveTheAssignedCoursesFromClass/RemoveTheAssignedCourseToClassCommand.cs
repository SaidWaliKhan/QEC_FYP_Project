using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.Users.Faculty.Command.RemoveTheAssignedCourseFromClass;

public record RemoveTheAssignedCourseFromClassCommand(int OrganizationId, int AssignmentId) : IRequest<Result<bool>>;