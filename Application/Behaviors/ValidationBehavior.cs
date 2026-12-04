using FluentValidation;
using MediatR;

namespace Application.Behaviors;

// Pipeline يعترض كل طلب قبل وصوله للـ Handler ويشغّل الـ Validators الخاصة به
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        // إذا ما في Validator لهذا الطلب نكمل مباشرة
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            // تشغيل كل الـ Validators وجمع الأخطاء
            var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, ct)));
            var failures = results.SelectMany(r => r.Errors).Where(f => f != null).ToList();

            // إذا في أخطاء نرمي استثناء ولا نصل للـ Handler
            if (failures.Count != 0)
                throw new ValidationException(failures);
        }

        // الطلب سليم، نمرره للـ Handler
        return await next();
    }
}
