namespace Qec.Application.Common.Interface.Service.FileExtractionService;
public interface IWordFileExtraction
{
    Task<string> ExtractTextAsync(Stream stream);

}