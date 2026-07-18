using QecWebApp.UI.Models.SharedModel.AssessmentsEnum;

namespace QecWebApp.UI.Models.AssessmentModel;

public class AssessmentResponseModel
{
    public int Id { get; set; }

    public string AssessmentTitle { get; set; } = string.Empty;

    public int BaseMarks { get; set; }

    public AssessmentCategory Category { get; set; }
}