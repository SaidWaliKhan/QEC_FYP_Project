namespace Qec.Application.Common.Interface.AiService;
public interface IKeywordExtractionAI
{
    Task<Dictionary<string, string>> ExtractKeywords(string text, List<string> keywords);
}