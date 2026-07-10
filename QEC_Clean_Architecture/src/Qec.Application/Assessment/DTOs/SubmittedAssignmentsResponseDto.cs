namespace Qec.Application.Assessment.DTOs;
public record SubmittedAssignmentsResponseDto(
int Id,
int SubmittedById,
double SimilarityScore,
int AssignmentTemplateId
 );