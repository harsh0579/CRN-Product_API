namespace CRN.ProductApi.API.Middleware;

/// <summary>
/// Adds a small set of standard security response headers to every response.
/// Covers the "protection against common web vulnerabilities using security headers"
/// item from the assessment's Security Measures list.
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "DENY";
        context.Response.Headers["Referrer-Policy"] = "no-referrer";
        context.Response.Headers["Content-Security-Policy"] = "default-src 'self'";

        await _next(context);
    }
}
