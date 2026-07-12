namespace Qec.Application.Document.DTOs;
public record ExtractedKeywordsFromDocResponseDto(
  int DocumentTemplateId,
  Dictionary<string, string> ExtractedKeywordValues
);