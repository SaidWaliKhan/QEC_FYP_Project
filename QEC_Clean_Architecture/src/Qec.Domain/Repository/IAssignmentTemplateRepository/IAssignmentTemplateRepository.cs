using Qec.Domain.Entities;

namespace Qec.Domain.Repository.IAssignmentTemplateRepository;
public interface IAssignmentTemplateRepository
{
    Task<List<AssignmentTemplate>> GetAssignmentTemplates(int organizationId, int classId);
    Task<AssignmentTemplate?> GetAssignmentTemplate(int organizationId, int assignmentTemplateId);

}