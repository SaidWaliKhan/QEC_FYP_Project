namespace Qec.Application.Common.Interface.Service.FileExtractionService;
public interface IPdfTextExtractor
{
    Task<string> ExtractTextAsync(Stream stream);
}