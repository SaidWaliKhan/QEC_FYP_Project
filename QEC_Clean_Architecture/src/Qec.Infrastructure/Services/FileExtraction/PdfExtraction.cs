using System.Text;
using Qec.Application.Common.Interface.Service.FileExtractionService;
using UglyToad.PdfPig;

namespace Qec.Infrastructure.Services.FileExtraction;
public class PdfExtraction : IPdfTextExtractor
{
    public async Task<string> ExtractTextAsync(Stream stream)
    {
        if (stream.CanSeek)
        {
            stream.Position = 0;
        }
        using var document = PdfDocument.Open(stream);
        var builder = new StringBuilder();

        foreach (var page in document.GetPages())
        {
            builder.AppendLine(page.Text);
        }
        return builder.ToString();
    }
}