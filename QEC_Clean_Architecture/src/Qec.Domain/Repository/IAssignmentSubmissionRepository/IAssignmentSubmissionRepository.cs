using Qec.Domain.Entities;

namespace Qec.Domain.Repository.IAssignmentSubmissionRepository;
public interface IAssignmentSubmissionRepository
{
    Task SubmitAssignment(AssignmentSubmission assignmentSubmission);
    Task<List<AssignmentSubmission>> GetSubmittedAssignments(int organizationId, int classId);
    Task<AssignmentSubmission?> GetSubmittedAssignment(int organizationId, int submittedBy, int assignmentTemplateId);

    Task SaveChangesInAssignmentSubmissionTable();
}