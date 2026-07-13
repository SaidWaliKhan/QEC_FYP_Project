using Mapster;
using Qec.Application.Assessment.DTOs;
using Qec.Domain.Entities;

namespace Qec.Application.Common.Mapping.Config;

public class AssessmentConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Domain.Entities.Assessment, AssessmentResponseDto>();
        config.NewConfig<StudentAssessment, GetStudentMarksDto>()
          .Map(des => des.Id, src => src.Id)
          .Map(des => des.StudentId, src => src.StudentId)
          .Map(des => des.ObtainedMarks, src => src.ObtainedMarks)
          .Map(des => des.Assessment.AssessmentTitle, src => src.Assessment.AssessmentTitle);

        config.NewConfig<AssignmentSubmission, SubmittedAssignmentsResponseDto>();
        config.NewConfig<AssignmentResponseDto, AssignmentTemplate>();

    ;
    }
}