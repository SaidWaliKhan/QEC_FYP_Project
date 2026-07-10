using MapsterMapper;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Assessment.Query.GetAllAssessmentsById;

public class GetAllAssessmentsByIdQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IAssessmentRepository assessmentRepository, IMapper mapper) : IRequestHandler<GetAllAssessmentsByIdQuery, Result<List<AssessmentResponseDto>>>
{
    public async Task<Result<List<AssessmentResponseDto>>> Handle (GetAllAssessmentsByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.OrganizationId <= 0 || request.ClassId <= 0)
        {
            return Result<List<AssessmentResponseDto>>.Error("Invalid parameter");
        }


        var org = await organizationRepository.GetOrganizationById(request.OrganizationId);

        if (org == null)
        {
            return Result<List<AssessmentResponseDto>>.Error("No Organization found");

        }


        var classId = await classRepository.GetClassById(org.Id, request.ClassId);
        if (classId == null)
        {
            return Result<List<AssessmentResponseDto>>.Error("No class found");
        }


        var assessment = assessmentRepository.GetAssessmentsByClassId(org.Id, classId.Id);

        var result = mapper.Map<List<AssessmentResponseDto>>(assessment);

        return Result<List<AssessmentResponseDto>>.Ok(result);


    }
}