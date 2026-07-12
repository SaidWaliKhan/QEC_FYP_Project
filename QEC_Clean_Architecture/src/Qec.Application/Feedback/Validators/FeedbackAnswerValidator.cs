using FluentValidation;
using Qec.Application.Feedback.Dtos;

public class FeedbackAnswerValidator : AbstractValidator<FeedbackAnswerDto>
{
    public FeedbackAnswerValidator()
    {
        RuleFor(x => x.Answer)
          .NotNull().WithMessage("Answer must not be null")
          .NotEmpty().WithMessage("Answer must not be empty")
          .MaximumLength(200).WithMessage("Answer cannot exceed 200 characters");
    }
}