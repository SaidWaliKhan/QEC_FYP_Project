
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Query.GetAllAssessmentsById;

public record GetAllAssessmentsByIdQuery
(
    int OrganizationId, int ClassId
) : IRequest<Result<List<AssessmentResponseDto>>>;