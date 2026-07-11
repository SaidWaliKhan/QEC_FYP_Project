using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Interface.Service.AiService;
using Qec.Application.Common.Interface.Service.FileExtractionService;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Command.GenerateMcqsWithAi;

public class GenerateMcqsWithAiCommandHandler(IWordFileExtraction wordFileExtraction, IAiService aiService) : IRequestHandler<GenerateMcqsWithAiCommand, Result<List<AiMcqResponseDto>>>
{
    public async Task<Result<List<AiMcqResponseDto>>> Handle (GenerateMcqsWithAiCommand request, CancellationToken cancellationToken)
    {
        using var stream = new MemoryStream(request.Dto.FileBuffer);
        var extractFile = await wordFileExtraction.ExtractTextAsync(stream);

        var mcqResult = await aiService.GenerateMcqWith(extractFile, request.Dto.NumberOfQuestions, request.Dto.McqComplexityLevel);

        if(!mcqResult.Any())
        {
            return Result<List<AiMcqResponseDto>>.Error("Something went wrong during creation mcqs");
        }


        return Result<List<AiMcqResponseDto>>.Ok(mcqResult);
    }
}