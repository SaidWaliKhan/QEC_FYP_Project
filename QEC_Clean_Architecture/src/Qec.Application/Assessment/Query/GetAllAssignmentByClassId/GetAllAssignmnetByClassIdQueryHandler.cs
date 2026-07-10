using MapsterMapper;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Entities;
using Qec.Domain.Repository.IAssignmentTemplateRepository;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Assessment.Query.GetAllAssignmentByClassId;

public class GetAllAssignmnetByClassIdQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IAssignmentTemplateRepository assignmentTemplateRepository, IMapper mapper) : IRequestHandler<GetAllAssignmnetByClassIdQuery, Result<List<AssignmentResponseDto>>>
{
    public async Task<Result<List<AssignmentResponseDto>>> Handle(GetAllAssignmnetByClassIdQuery request, CancellationToken cancellationToken)
    {
        if (request.OrganizationId <= 0 || request.ClassId <= 0)
        {
            return Result<List<AssignmentResponseDto>>.Error("Invalid Parameters");
        }

        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
        if (organization == null)
        {
            return Result<List<AssignmentResponseDto>>.Error("No Organization Found");
        }

        var classEntity = await classRepository.GetClassById(organization.Id, request.ClassId);
        if (classEntity == null)
        {
            return Result<List<AssignmentResponseDto>>.Error("No Class Found");
        }

        var assignment = await assignmentTemplateRepository.GetAssignmentTemplates(organization.Id, classEntity.Id);

        if (!assignment.Any())
        {
            return Result<List<AssignmentResponseDto>>.Error("No Assignments Uploaded yet");
        }

        return Result<List<AssignmentResponseDto>>.Ok(mapper.Map<List<AssignmentResponseDto>>(assignment));

    }
}