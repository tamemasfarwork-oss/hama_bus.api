using FluentValidation;

namespace Application.Featrues.Stops.Command;

// التحقق من صحة بيانات إضافة محطة قبل تنفيذها
public class CreateStopValidator : AbstractValidator<CreateStopCommand>
{
    public CreateStopValidator()
    {
        // اسم المحطة مطلوب وبحد أقصى 150 حرف
        RuleFor(x => x.StopName)
            .NotEmpty().WithMessage("StopName is required.")
            .MaximumLength(150);

        // خط العرض لازم يكون بين -90 و 90
        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m).WithMessage("Latitude must be between -90 and 90.");

        // خط الطول لازم يكون بين -180 و 180
        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m).WithMessage("Longitude must be between -180 and 180.");

        // الأسماء البديلة اختيارية وبحد أقصى 500 حرف
        RuleFor(x => x.Aliases)
            .MaximumLength(500);
    }
}
