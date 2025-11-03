using System.Net;
using System.Text.Json;

public class ExceptionMiddleware
{
    private readonly RequestDelegate next;
    private readonly IWebHostEnvironment env;

    public ExceptionMiddleware(RequestDelegate next, IWebHostEnvironment env)
    {
        this.next = next;
        this.env = env;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await next(httpContext);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        int statusCode = (exception is AppException appEx) ? appEx.StatusCode : (int)HttpStatusCode.InternalServerError;

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = ApiResponse<string>.ErrorResponse(exception.Message, statusCode, env.IsDevelopment() ? exception.StackTrace : null);

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}

