using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;

namespace Qec.Application.Course.Command.Create;

public record CreateCourseCommand
(
    CreateCourseDto Dto
) : IRequest<Result<CourseResponseDto>>;
