
namespace Qec.Application.Common.Interface.Service.FileExtractionService;
public interface IFileExtractionService
{
    Task<string> ExtractTextAsync(Stream stream, string fileName);
}