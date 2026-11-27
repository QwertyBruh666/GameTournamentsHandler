using Application.Exceptions;

namespace Web.Middlewares;

public class ExceptionsMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next.Invoke(context);
        }
        catch (Exception e)
        {
            context.Response.StatusCode = e switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                ForbiddenException => StatusCodes.Status403Forbidden,
                ConflictException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };
            
            if(context.Response.StatusCode == StatusCodes.Status500InternalServerError)
                await context.Response.WriteAsJsonAsync(e);
            else 
                await context.Response.WriteAsJsonAsync(e.Message);
        }
    }
}

public static class ExceptionsMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionsMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionsMiddleware>();
    }
}