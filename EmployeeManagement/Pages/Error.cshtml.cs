using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeManagement.Pages;

[ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
public class ErrorModel : PageModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public string Title { get; private set; } = "Произошла ошибка";

    public string Message { get; private set; }
        = "К сожалению, при обработке вашего запроса произошла ошибка. Попробуйте повторить действие позже.";

    public void OnGet(int? statusCode)
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

        if (statusCode is null)
        {
            return;
        }

        Response.StatusCode = statusCode.Value;

        (Title, Message) = statusCode.Value switch
        {
            StatusCodes.Status400BadRequest => (
                "Некорректные данные",
                "Проверьте введённые данные и попробуйте снова."),
            StatusCodes.Status404NotFound => (
                "Запись не найдена",
                "Возможно, запись уже удалена или ссылка устарела."),
            StatusCodes.Status409Conflict => (
                "Не удалось сохранить изменения",
                "Возможно, запись с такими данными уже существует."),
            _ => (
                "Произошла ошибка",
                "К сожалению, при обработке вашего запроса произошла ошибка. Попробуйте повторить действие позже.")
        };
    }
}
