using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Query.GetSubmittedAssignments;

public record GetSubmittedAssignmentsQuery
(
    int OrganizationId, int ClassId
) : IRequest<Result<List<SubmittedAssignmentsResponseDto>>>;
