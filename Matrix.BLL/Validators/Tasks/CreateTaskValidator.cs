using FluentValidation;
using Matrix.BLL.Commands.TaskRecords.Create;
using Matrix.BLL.Constants;
namespace Matrix.BLL.Validators.Tasks;

public class CreateTaskValidator : AbstractValidator<CreateTaskRecordCommand>
{
    public CreateTaskValidator()
    {
        RuleFor(x => x.Request.CoefficientsJson)
            .NotEmpty().WithMessage(TasksConstants.CoefficientsJsonRequired);

        RuleFor(x => x.Request.ConstantsJson)
            .NotEmpty().WithMessage(TasksConstants.ConstantsRequired);

        RuleFor(x => x.Request.Description)
            .MaximumLength(TasksConstants.MaxDescriptionLength).WithMessage(TasksConstants.ToLongDescription);
    }
}