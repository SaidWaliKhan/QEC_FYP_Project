using Qec.Domain.Entities;

namespace Qec.Domain.Repository.IAssessmentRepository;

public interface IAssessmentRepository
{
    Task<Assessment> CreateAssessment(Assessment assessment);
    Task<List<Assessment>> GetAllAssessmentsByClassId(int organizationId, int classId);

    Task<Assessment?> GetAssessmentsByClassId(int organizationId, int classId);
    Task SaveChangesInAssessmentTable();

}