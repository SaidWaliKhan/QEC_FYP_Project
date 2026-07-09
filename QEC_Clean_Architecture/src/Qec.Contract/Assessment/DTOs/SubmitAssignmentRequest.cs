namespace Qec.Contract.Assessment.DTOs;
public record SubmitAssignmentRequest(
   int OrganizationId,
   int SubmittedBy,
   byte[] FileBuffer,
   int AssessmentId
);