using MapsterMapper;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IMcqAssessmentOnlineRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Assessment.Query.GetMcqAssessmentForSubmisson;

public class GetMcqAssessmentForSubmissonQueryHandler(IOrganizationRepository organizationRepository, IMcqAssessmentOnlineRepository mcqAssessmentOnlineRepository, IMapper mapper) : IRequestHandler<GetMcqAssessmentForSubmissonQuery, Result<McqAssessmentResponseDto>>
{
    public async Task<Result<McqAssessmentResponseDto>> Handle (GetMcqAssessmentForSubmissonQuery request, CancellationToken cancellationToken)
    {
        if (request.OrganizationId <= 0 || request.AssessmentId <= 0)
        {
            return Result<McqAssessmentResponseDto>.Error("Invalid parameter");
        }


        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
        if (organization == null)
        {
            return Result<McqAssessmentResponseDto>.Error("No organization found");
        }

        var mcqAssessment = await mcqAssessmentOnlineRepository.GetMcqAssessment(organization.Id, request.AssessmentId);
        if (mcqAssessment == null)
        {
            return Result<McqAssessmentResponseDto>.Error("No assessment uploaded yes");

        }

        var result = mapper.Map<McqAssessmentResponseDto>(mcqAssessment);

        return Result<McqAssessmentResponseDto>.Ok(result);
    }
}