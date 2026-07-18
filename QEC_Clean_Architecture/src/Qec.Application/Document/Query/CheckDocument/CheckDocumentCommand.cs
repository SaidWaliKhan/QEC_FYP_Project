using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Query.CheckDocument;

public record CheckDocumentCommand(int OrganizationId, int UserId, SubmitDocumentDto Dto) : IRequest<Result<ExtractedKeywordsFromDocResponseDto>>;