using Qec.Domain.Entities;

namespace Qec.Domain.Repository.IMcqAssessmentOnlineRepository;

public interface IMcqAssessmentOnlineRepository
{
    Task<McqAssessmentOnline> CreateOnlineMcqAssessment(McqAssessmentOnline mcqAssessmentOnline);
    Task<McqAssessmentOnline?> GetMcqAssessment(int organizationId, int assessmentId);
    Task SaveChangesInMcqTableTask();
}