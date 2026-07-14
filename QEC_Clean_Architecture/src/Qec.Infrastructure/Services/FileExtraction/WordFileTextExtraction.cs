using DocumentFormat.OpenXml.Packaging;
using Qec.Application.Common.Interface.Service.FileExtractionService;

namespace Qec.Infrastructure.Services.FileExtraction;

public class WordFileTextExtraction : IWordFileExtraction
{
    public async Task<string> ExtractTextAsync(Stream stream)
    {
        try
        {
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            ms.Position = 0;

            using var doc = WordprocessingDocument.Open(ms, false);
            return doc.MainDocumentPart?.Document?.Body?.InnerText ?? string.Empty;
        }
        catch (Exception e)
        {
            throw new InvalidOperationException($"Could not read file: {e.Message}", e);
        }
    }
}