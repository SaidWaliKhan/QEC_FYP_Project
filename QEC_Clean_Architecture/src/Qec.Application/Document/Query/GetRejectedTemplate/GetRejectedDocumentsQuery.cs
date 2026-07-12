using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;
namespace Qec.Application.Document.Query.GetRejectedTemplate;
public record GetRejectedDocumentsQuery(int OrganizationId, int SubmittedById) : IRequest<Result<List<RejectedDocumentResponseDto>>>;