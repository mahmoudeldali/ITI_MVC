namespace ITI_MVC.Middlewares;

public class RequestLoggingMiddleware(RequestDelegate next)
{
	public async Task InvokeAsync(HttpContext context)
	{
		Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {context.Request.Method} {context.Request.Path} from {context.Connection.RemoteIpAddress}");

		await next(context);
	}	
}

public static class RequestLoggingMiddlewareExtensions
{
	public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
	{
		return builder.UseMiddleware<RequestLoggingMiddleware>();
	}
}