using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Query.GetAllAssignmentByClassId;

public record GetAllAssignmnetByClassIdQuery
(
    int OrganizationId, int ClassId
) : IRequest<Result<List<AssignmentResponseDto>>>;
