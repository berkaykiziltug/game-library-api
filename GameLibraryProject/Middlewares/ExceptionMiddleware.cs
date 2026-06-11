public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch(Exception e)
        {
            switch (e)
            {
                case KeyNotFoundException:
                    context.Response.StatusCode = 404;
                    await context.Response.WriteAsJsonAsync(new{message = e.Message});
                break;
                case InvalidOperationException:
                    context.Response.StatusCode = 409;
                    await context.Response.WriteAsJsonAsync(new{message = e.Message});
                break;
                default:
                    context.Response.StatusCode =500;
                    await context.Response.WriteAsJsonAsync(new {message = e.Message});
                break;

            }
        }
    }
}