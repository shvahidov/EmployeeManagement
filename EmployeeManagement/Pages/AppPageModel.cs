using FluentValidation;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Presentation.Pages;

/// <summary>
/// Общая база Razor Pages: позволяет вернуть ошибки FluentValidation
/// на форму вместо редиректа на страницу ошибки.
/// </summary>
public abstract class AppPageModel : PageModel
{
    protected void AddValidationErrors(
        ValidationException exception,
        string propertyPrefix = "")
    {
        foreach (var error in exception.Errors)
        {
            var key = string.IsNullOrEmpty(propertyPrefix)
                      || string.IsNullOrEmpty(error.PropertyName)
                ? string.Empty
                : $"{propertyPrefix}.{error.PropertyName}";

            ModelState.AddModelError(key, error.ErrorMessage);
        }
    }
}
