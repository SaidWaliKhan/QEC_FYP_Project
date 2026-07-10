using MapsterMapper;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAssignmentSubmissionRepository;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Assessment.Query.GetSubmittedAssignments;

public class GetSubmittedAssignmentsQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IAssignmentSubmissionRepository assignmentSubmissionRepository, IMapper mapper) : IRequestHandler<GetSubmittedAssignmentsQuery, Result<List<SubmittedAssignmentsResponseDto>>>
{
    public async Task<Result<List<SubmittedAssignmentsResponseDto>>> Handle(GetSubmittedAssignmentsQuery request, CancellationToken cancellationToken)
    {
        if(request.OrganizationId <=0 || request.ClassId <=0)
        {
            throw new InvalidOperationException("Invalid Parameter");
        }


        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
        if (organization == null)
        {
            return Result<List<SubmittedAssignmentsResponseDto>>.Error("No organization found");
        }

        var classEntity = await classRepository.GetClassById(request.ClassId, organization.Id);
        if (classEntity == null)
        {
            return Result<List<SubmittedAssignmentsResponseDto>>.Error("No class found");
        }


        var sumittedAssignments = await assignmentSubmissionRepository.GetSubmittedAssignments(organization.Id, classEntity.Id);
        if (!sumittedAssignments.Any())
        {
            return Result<List<SubmittedAssignmentsResponseDto>>.Error("No Assignments Uploaded yet");

        }

        return Result<List<SubmittedAssignmentsResponseDto>>.Ok(mapper.Map<List<SubmittedAssignmentsResponseDto>>(sumittedAssignments));



    }
}