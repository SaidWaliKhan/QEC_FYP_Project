using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Query.GetStudentMarks;

public record GetStudentMarksQuery
(
    int StudentId, int OrganizationId, int ClassId

) : IRequest<Result<List<GetStudentMarksDto>>>;