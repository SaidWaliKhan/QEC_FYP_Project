using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.Course.Command.Delete;

public record DeleteCourseCommand(int OrganizationId, int CourseId) : IRequest<Result<bool>>;