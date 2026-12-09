using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookLibrary.WebApi.Filters;

/// <summary>
/// Глобальний асинхронний фільтр конвеєра ASP.NET Core, який автоматично виконує FluentValidation
/// (включно з асинхронними семантичними перевірками через БД) перед викликом дій контролера
/// та повертає структуровану відповідь ValidationProblemDetails (HTTP 400).
/// </summary>
public sealed class FluentValidationActionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var serviceProvider = context.HttpContext.RequestServices;
        var errors = new Dictionary<string, List<string>>();

        foreach (var (_, argument) in context.ActionArguments)
        {
            if (argument is null)
            {
                continue;
            }

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (serviceProvider.GetService(validatorType) is not IValidator validator)
            {
                continue;
            }

            var validationContext = new ValidationContext<object>(argument);
            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

            if (!result.IsValid)
            {
                foreach (var failure in result.Errors)
                {
                    if (!errors.TryGetValue(failure.PropertyName, out var list))
                    {
                        list = [];
                        errors[failure.PropertyName] = list;
                    }

                    list.Add(failure.ErrorMessage);
                }
            }
        }

        if (errors.Count > 0)
        {
            var problemDetails = new ValidationProblemDetails(
                errors.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray()))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Помилка валідації вхідних даних",
                Detail = "Один або кілька параметрів запиту не пройшли перевірку FluentValidation."
            };

            context.Result = new BadRequestObjectResult(problemDetails)
            {
                ContentTypes = { "application/problem+json" }
            };
            return;
        }

        await next();
    }
}
