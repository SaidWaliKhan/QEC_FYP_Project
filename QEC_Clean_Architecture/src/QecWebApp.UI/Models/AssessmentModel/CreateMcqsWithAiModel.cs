
using QecWebApp.UI.Models.SharedModel.ComplexityEnum;

namespace QecWebApp.UI.Models.AssessmentModel;

public class CreateMcqsWithAiModel
{
    public int NumberOfQuestions { get; set; }
    public byte[] FileBuffer { get; set; } = Array.Empty<byte>();
    public McqComplexityEnum McqComplexityLevel { get; set; }
}