using FluentValidation;

namespace MyPlan.Api.Validators;

public class PlanItemValidator : AbstractValidator<PlanItem>
{
    public PlanItemValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("标题不能为空")
            .MaximumLength(200).WithMessage("标题长度不能超过 200 个字符");

        RuleFor(x => x.Content)
            .MaximumLength(5000).WithMessage("内容长度不能超过 5000 个字符");

        RuleFor(x => x.AiFeedback)
            .MaximumLength(2000).WithMessage("AI 反馈长度不能超过 2000 个字符");

        RuleFor(x => x.Priority)
            .InclusiveBetween(1, 3).WithMessage("优先级必须在 1-3 之间");
    }
}
