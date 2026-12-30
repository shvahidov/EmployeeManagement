using System.Security.Cryptography;

namespace Presentation.Middleware;

public sealed class SecurityHeadersMiddleware
{
    public const string CspNonceKey = "CspNonce";

    private const string ContentSecurityPolicy =
        "default-src 'self'; "
        + "base-uri 'self'; "
        + "object-src 'none'; "
        + "frame-ancestors 'none'; "
        + "form-action 'self'; "
        + "img-src 'self' data:; "
        + "font-src 'self' data:; "
        + "style-src 'self' https://cdn.jsdelivr.net; "
        + "script-src 'self' https://cdn.jsdelivr.net https://cdnjs.cloudflare.com; "
        + "connect-src 'self'";

    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var nonceBytes = RandomNumberGenerator.GetBytes(32);
        var nonce = Convert.ToBase64String(nonceBytes);

        context.Items[CspNonceKey] = nonce;

        // OnStarting срабатывает и после редиректа из
        // GlobalExceptionMiddleware, поэтому заголовки попадут
        // и на страницу ошибки.
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;

            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers["Permissions-Policy"] =
                "camera=(), microphone=(), geolocation=(), payment=()";
            headers["Cross-Origin-Opener-Policy"] = "same-origin";
            headers["X-Permitted-Cross-Domain-Policies"] = "none";
            headers["Content-Security-Policy"] =
                ContentSecurityPolicy.Replace(
                    "script-src 'self'",
                    $"script-src 'self' 'nonce-{nonce}'");

            return Task.CompletedTask;
        });

        await _next(context);
    }
}
