using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Query.GetMcqAssessmentForSubmisson;

public record GetMcqAssessmentForSubmissonQuery
(
    int OrganizationId, int AssessmentId
) : IRequest<Result<McqAssessmentResponseDto>>;